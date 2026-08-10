using System.Collections;
using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public class BossEnemy : EnemyBase
{
    [Header("Detección y Ataque")]
    [SerializeField] private float detectionRange = 8f;
    [SerializeField] private float attackRange = 1.5f;
    [SerializeField] private float moveSpeed = 1.5f;
    [SerializeField] private float attackCooldown = 1.5f;

    [Header("Muerte y Victoria")]
    [Tooltip("Duración en segundos de la animación de muerte antes de mostrar la victoria")]
    [SerializeField] private float deathAnimationDuration = 2.0f;

    private static readonly int AttackTrigger = Animator.StringToHash("Attack");
    private static readonly int HurtTrigger = Animator.StringToHash("Hurt");
    private static readonly int DeathTrigger = Animator.StringToHash("Death");

    private Rigidbody2D rb;
    private Collider2D col;
    private float attackTimer;
    private bool isDying = false;

    protected override void Awake()
    {
        base.Awake();
        rb = GetComponent<Rigidbody2D>();
        col = GetComponent<Collider2D>();
    }

    private void Update()
    {
        if (isDefeated || isDying) return;

        float? distance = DistanceToPlayer();
        if (distance == null) return;

        attackTimer -= Time.deltaTime;

        if (distance <= attackRange)
        {
            rb.linearVelocity = Vector2.zero;
            ResetAnimatorMovement();

            if (attackTimer <= 0f)
            {
                PerformAttack();
                attackTimer = attackCooldown;
            }
        }
        else if (distance <= detectionRange)
        {
            MoveTowardsPlayer();
        }
        else
        {
            rb.linearVelocity = Vector2.zero;
            ResetAnimatorMovement();
        }
    }

    private void MoveTowardsPlayer()
    {
        if (playerTransform == null) return;

        Vector2 direction = ((Vector2)playerTransform.position - rb.position).normalized;
        rb.linearVelocity = direction * moveSpeed;

        if (animator != null)
        {
            animator.SetFloat("moveX", Mathf.Abs(direction.x) > 0.2f ? direction.x : 0f);
            animator.SetFloat("moveY", direction.y);
        }

        FaceDirection(direction.x);
    }

    private void ResetAnimatorMovement()
    {
        if (animator != null)
        {
            animator.SetFloat("moveX", 0f);
            animator.SetFloat("moveY", 0f);
        }
    }

    private void PerformAttack()
    {
        if (animator != null)
        {
            animator.SetTrigger(AttackTrigger);
        }
    }

    public override void TakeDamage(int damage)
    {
        if (isDefeated || isDying) return;

        // Gestionamos la vida directamente para evitar que EnemyBase destruya el GameObject
        currentHealth -= damage;
        Debug.Log($"[BOSS] Recibió daño. Vida restante: {currentHealth}");

        if (currentHealth > 0)
        {
            if (animator != null) animator.SetTrigger(HurtTrigger);
        }
        else
        {
            Die();
        }
    }

    private void Die()
    {
        if (isDying) return;
        isDying = true;
        isDefeated = true;

        Debug.Log("[BOSS] Secuencia de muerte iniciada.");

        // Desactivar movimiento y colisiones
        rb.linearVelocity = Vector2.zero;
        if (col != null) col.enabled = false;
        ResetAnimatorMovement();

        // Reproducir animación de muerte
        if (animator != null)
        {
            animator.SetTrigger(DeathTrigger);
        }

        StartCoroutine(DeathSequenceRoutine());
    }

    private IEnumerator DeathSequenceRoutine()
    {
        Debug.Log($"[BOSS] Esperando {deathAnimationDuration} segundos en tiempo real...");

        // WaitForSecondsRealtime garantiza que continúe sin importar la escala de tiempo
        yield return new WaitForSecondsRealtime(deathAnimationDuration);

        Debug.Log("[BOSS] Tiempo completado. Buscando GameStateManager...");

        GameStateManager gsm = FindFirstObjectByType<GameStateManager>();
        if (gsm != null)
        {
            Debug.Log("[BOSS] GameStateManager encontrado. ¡Ejecutando TriggerVictory()!");
            gsm.TriggerVictory();
        }
        else
        {
            Debug.LogError("[BOSS] ERROR: No se encontró GameStateManager en esta escena.");
        }

        Destroy(gameObject);
    }

    private void FaceDirection(float horizontalDirection)
    {
        if (Mathf.Abs(horizontalDirection) < 0.01f || spriteRenderer == null) return;
        spriteRenderer.flipX = horizontalDirection < 0f;
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, detectionRange);
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, attackRange);
    }
}
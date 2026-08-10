using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public class BossEnemy : EnemyBase
{
    [Header("Detección y Ataque")]
    [SerializeField] private float detectionRange = 8f;
    [SerializeField] private float attackRange = 1.5f;
    [SerializeField] private float moveSpeed = 1.5f;
    [SerializeField] private float attackCooldown = 1.5f;

    private static readonly int AttackTrigger = Animator.StringToHash("Attack");
    private static readonly int HurtTrigger = Animator.StringToHash("Hurt");
    private static readonly int DeathTrigger = Animator.StringToHash("Death");

    private Rigidbody2D rb;
    private Collider2D col;
    private float attackTimer;

    protected override void Awake()
    {
        base.Awake();
        rb = GetComponent<Rigidbody2D>();
        col = GetComponent<Collider2D>();
    }

    private void Update()
    {
        if (isDefeated) return;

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
        if (isDefeated) return;

        // base.TakeDamage gestiona la reducción de vida y llama a TryMarkDefeated() / OnEnemyDefeated
        base.TakeDamage(damage);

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
        isDefeated = true;
        rb.linearVelocity = Vector2.zero;
        ResetAnimatorMovement();

        if (col != null) col.enabled = false;

        if (animator != null) animator.SetTrigger(DeathTrigger);

        // Se destruye después de permitir que finalice la animación de muerte
        Destroy(gameObject, 2.5f);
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
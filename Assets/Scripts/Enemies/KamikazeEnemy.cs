using UnityEngine;

/// <summary>
/// Enemigo kamikaze (pez): se acerca al jugador y, al estar en rango,
/// detona una sola vez aplicando dano en un radio de explosion, despues
/// se autodestruye. A diferencia de MeleeEnemy, no ataca en loop.
/// </summary>
[RequireComponent(typeof(Rigidbody2D))]
public class KamikazeEnemy : EnemyBase
{
    [Header("Deteccion y movimiento")]
    [SerializeField] private float detectionRange = 4f;
    [SerializeField] private float moveSpeed = 1.5f;

    [Header("Explosion")]
    [SerializeField] private float explodeRange = 0.6f;
    [SerializeField] private float explosionRadius = 1.2f;
    [SerializeField] private int explosionDamage = 1;
    [Tooltip("Capa del jugador para el chequeo de radio (evita golpear otros enemigos por error).")]
    [SerializeField] private LayerMask playerLayer;
    [Tooltip("Tiempo que dura la animacion de explosion antes de destruir el objeto.")]
    [SerializeField] private float destroyDelay = 0.4f;

    private static readonly int DeathTrigger = Animator.StringToHash("Death");

    private Rigidbody2D rb;
    private bool hasExploded;

    protected override void Awake()
    {
        base.Awake();
        rb = GetComponent<Rigidbody2D>();
    }

    private void Update()
    {
        if (isDefeated || hasExploded) return;

        float? distance = DistanceToPlayer();
        if (distance == null) return;

        if (distance <= explodeRange)
        {
            Explode();
        }
        else if (distance <= detectionRange)
        {
            MoveTowardsPlayer();
        }
        else
        {
            rb.linearVelocity = Vector2.zero;
        }
    }

    private void MoveTowardsPlayer()
    {
        Vector2 direction = ((Vector2)playerTransform.position - rb.position).normalized;
        rb.linearVelocity = direction * moveSpeed;

        if (spriteRenderer != null && Mathf.Abs(direction.x) > 0.01f)
        {
            spriteRenderer.flipX = direction.x < 0f;
        }
    }

    protected override void Defeat()
{
    if (!TryMarkDefeated()) return;

    hasExploded = true;
    rb.linearVelocity = Vector2.zero;

    Collider2D col = GetComponent<Collider2D>();
    if (col != null)
    {
        col.enabled = false;
    }

    if (animator != null)
    {
        animator.SetTrigger(DeathTrigger);
    }

    Destroy(gameObject, destroyDelay);
}
    private void Explode()
    {
        hasExploded = true;
        rb.linearVelocity = Vector2.zero;

        if (animator != null)
        {
            animator.SetTrigger(DeathTrigger);
        }

        // Dano por radio: golpea al jugador aunque no haya contacto directo con el collider del pez.
        Collider2D[] hits = Physics2D.OverlapCircleAll(transform.position, explosionRadius, playerLayer);
        foreach (Collider2D hit in hits)
        {
            PlayerHealth playerHealth = hit.GetComponent<PlayerHealth>();
            if (playerHealth == null)
            {
                playerHealth = hit.GetComponentInParent<PlayerHealth>();
            }

            if (playerHealth != null)
            {
                playerHealth.TakeDamage(explosionDamage);
                break; // solo hay un jugador, no hace falta seguir iterando
            }
        }

        // Se destruye tras un breve delay para que la animacion de explosion alcance a reproducirse.
        Destroy(gameObject, destroyDelay);
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, detectionRange);
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, explodeRange);
        Gizmos.color = new Color(1f, 0.5f, 0f);
        Gizmos.DrawWireSphere(transform.position, explosionRadius);
    }
}

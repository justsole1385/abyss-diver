using UnityEngine;

/// <summary>
/// Enemigo tipo Triton: detecta al jugador dentro de un rango y dispara
/// proyectiles hacia el con un intervalo controlado.
/// </summary>
public class ShootingEnemy : EnemyBase
{
    [Header("Deteccion")]
    [SerializeField] private float detectionRange = 5f;

    [Header("Disparo")]
    [SerializeField] private float attackInterval = 2f;
    [SerializeField] private GameObject projectilePrefab;
    [SerializeField] private Transform projectileSpawnPoint;
    [SerializeField] private float projectileSpeed = 3f;

    [Header("Muerte")]
    [SerializeField] private float deathDuration = 0.6f;

    private static readonly int ShootTrigger =
        Animator.StringToHash("Shoot");

    private static readonly int HurtTrigger =
        Animator.StringToHash("Hurt");

    private static readonly int DeathTrigger =
        Animator.StringToHash("Death");

    private float attackTimer;

    protected override void Start()
    {
        base.Start();

        if (projectileSpawnPoint == null)
        {
            Transform found = transform.Find("ProjectileSpawn");

            if (found != null)
            {
                projectileSpawnPoint = found;
            }
            else
            {
                projectileSpawnPoint = transform;
            }
        }
    }

    private void Update()
    {
        // Una vez derrotado deja inmediatamente de detectar/disparar.
        if (isDefeated) return;

        float? distance = DistanceToPlayer();

        if (distance == null) return;

        attackTimer -= Time.deltaTime;

        if (distance <= detectionRange)
        {
            FacePlayer();

            if (attackTimer <= 0f)
            {
                Shoot();
                attackTimer = attackInterval;
            }
        }
    }

    private void FacePlayer()
    {
        if (spriteRenderer == null || playerTransform == null) return;

        float direction =
            playerTransform.position.x - transform.position.x;

        if (Mathf.Abs(direction) > 0.01f)
        {
            spriteRenderer.flipX = direction < 0f;
        }
    }

    private void Shoot()
    {
        if (animator != null)
        {
            animator.SetTrigger(ShootTrigger);
        }

        if (projectilePrefab == null || playerTransform == null) return;

        GameObject projectileObject = Instantiate(
            projectilePrefab,
            projectileSpawnPoint.position,
            Quaternion.identity
        );

        Vector2 direction =
            ((Vector2)playerTransform.position -
             (Vector2)projectileSpawnPoint.position).normalized;

        EnemyProjectile projectile =
            projectileObject.GetComponent<EnemyProjectile>();

        if (projectile != null)
        {
            projectile.Launch(direction, projectileSpeed);
        }
    }

    public override void TakeDamage(int amount = 1)
    {
        // EnemyBase resta la vida y, si llega a cero,
        // llamara automaticamente a nuestro Defeat().
        base.TakeDamage(amount);

        // Si sobrevivio al golpe, muestra Hurt.
        if (!isDefeated && animator != null)
        {
            animator.SetTrigger(HurtTrigger);
        }
    }

    protected override void Defeat()
    {
        // Marca la muerte y dispara OnEnemyDefeated.
        if (!TryMarkDefeated()) return;

        // Detiene cualquier movimiento fisico que pudiera tener.
        Rigidbody2D rb = GetComponent<Rigidbody2D>();

        if (rb != null)
        {
            rb.linearVelocity = Vector2.zero;
        }

        // Ya muerto no debe seguir colisionando ni recibiendo disparos.
        Collider2D[] colliders =
            GetComponentsInChildren<Collider2D>();

        foreach (Collider2D col in colliders)
        {
            col.enabled = false;
        }

        // Reproduce la animacion Death.
        if (animator != null)
        {
            animator.ResetTrigger(HurtTrigger);
            animator.ResetTrigger(ShootTrigger);
            animator.SetTrigger(DeathTrigger);
        }

        // Espera para permitir que Death termine.
        Destroy(gameObject, deathDuration);
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.cyan;
        Gizmos.DrawWireSphere(transform.position, detectionRange);
    }
}
using UnityEngine;

/// <summary>
/// Enemigo tipo pez: detecta al jugador dentro de un rango y dispara
/// proyectiles hacia el con un intervalo controlado. No se acerca al
/// jugador, solo se orienta y ataca a distancia.
/// Requiere un punto hijo "ProjectileSpawn" y el prefab de EnemyProjectile.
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

    private static readonly int ShootTrigger = Animator.StringToHash("Shoot");

    private float attackTimer;

    protected override void Start()
    {
        base.Start();

        if (projectileSpawnPoint == null)
        {
            // Fallback por si no se asigno manualmente en el inspector.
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

        float direction = playerTransform.position.x - transform.position.x;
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

        GameObject projectileObject = Instantiate(projectilePrefab, projectileSpawnPoint.position, Quaternion.identity);

        Vector2 direction = ((Vector2)playerTransform.position - (Vector2)projectileSpawnPoint.position).normalized;

        EnemyProjectile projectile = projectileObject.GetComponent<EnemyProjectile>();
        if (projectile != null)
        {
            projectile.Launch(direction, projectileSpeed);
        }
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.cyan;
        Gizmos.DrawWireSphere(transform.position, detectionRange);
    }
}

using UnityEngine;

[RequireComponent(typeof(PlayerController))]
public class PlayerShooter : MonoBehaviour
{
    [Header("Disparo")]
    [SerializeField] private GameObject projectilePrefab;
    [SerializeField] private Transform projectileSpawnPoint;
    [SerializeField] private float fireCooldown = 0.4f;

    private PlayerController playerController;
    private float nextFireTime;

    // Empieza mirando a la derecha.
    private Vector2 facingDirection = Vector2.right;

    private void Awake()
    {
        playerController = GetComponent<PlayerController>();
    }

    private void Update()
    {
        Vector2 input = playerController.MovementInput;

        // Solo actualizamos dirección cuando hay movimiento horizontal.
        if (Mathf.Abs(input.x) > 0.01f)
        {
            facingDirection = input.x > 0f
                ? Vector2.right
                : Vector2.left;
        }

        if (Input.GetKeyDown(KeyCode.E) && Time.time >= nextFireTime)
        {
            Shoot();
            nextFireTime = Time.time + fireCooldown;
        }
    }

    private void Shoot()
    {
        if (projectilePrefab == null || projectileSpawnPoint == null)
            return;

        Vector3 spawnPosition = projectileSpawnPoint.position;

        // Hace que el mismo spawn sirva para izquierda/derecha.
        float offset = Mathf.Abs(projectileSpawnPoint.localPosition.x);
        spawnPosition.x = transform.position.x +
                          offset * facingDirection.x;

        GameObject projectileObject = Instantiate(
            projectilePrefab,
            spawnPosition,
            Quaternion.identity
        );

        PlayerProjectile projectile =
            projectileObject.GetComponent<PlayerProjectile>();

        if (projectile != null)
        {
            projectile.Launch(facingDirection);
        }
    }
}
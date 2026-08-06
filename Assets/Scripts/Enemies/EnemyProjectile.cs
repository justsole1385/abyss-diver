using UnityEngine;

/// <summary>
/// Proyectil disparado por ShootingEnemy. Se mueve en linea recta a velocidad
/// constante, se autodestruye tras su tiempo de vida o al chocar contra el
/// entorno. El dano al jugador lo aplica DamageSource (mismo prefab), no este
/// script.
/// </summary>
[RequireComponent(typeof(Rigidbody2D))]
public class EnemyProjectile : MonoBehaviour
{
    [Header("Movimiento")]
    [SerializeField] private float defaultSpeed = 3f;
    [SerializeField] private float lifetimeSeconds = 4f;

    [Header("Colisión con el entorno")]
    [Tooltip("Capas contra las que el proyectil se destruye (paredes, rocas, etc.), sin contar al jugador.")]
    [SerializeField] private LayerMask environmentLayers;

    private Rigidbody2D rb;
    private Vector2 direction = Vector2.left;
    private float speed;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        speed = defaultSpeed;
    }

    private void Start()
    {
        Destroy(gameObject, lifetimeSeconds);
    }

    /// <summary>
    /// Configura direccion y velocidad del proyectil. Debe llamarse justo
    /// despues de instanciarlo (lo hace ShootingEnemy).
    /// </summary>
    public void Launch(Vector2 launchDirection, float launchSpeed)
    {
        direction = launchDirection.normalized;
        speed = launchSpeed > 0f ? launchSpeed : defaultSpeed;

        rb.linearVelocity = direction * speed;

        // Orienta el sprite en la direccion del disparo.
        float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;
        transform.rotation = Quaternion.Euler(0f, 0f, angle);
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        // Si choca contra el entorno (pared, roca), se destruye sin aplicar dano.
        // El impacto contra el jugador lo maneja DamageSource por separado.
        if (((1 << other.gameObject.layer) & environmentLayers) != 0)
        {
            Destroy(gameObject);
        }
    }
}

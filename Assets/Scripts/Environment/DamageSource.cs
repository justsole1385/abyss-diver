using UnityEngine;

/// <summary>
/// Componente reutilizable que aplica dano al jugador al entrar en contacto.
/// Se agrega a minas, obstaculos, enemigos (cuerpo a cuerpo) y proyectiles.
/// </summary>
[RequireComponent(typeof(Collider2D))]
public class DamageSource : MonoBehaviour
{
    [Header("Dano")]
    [SerializeField] private int damageAmount = 1;

    [Tooltip("Si esta activo, el objeto se destruye o desactiva al golpear al jugador (util para proyectiles y minas).")]
    [SerializeField] private bool consumeOnHit = false;

    [Tooltip("Si es true usa Destroy, si es false usa SetActive(false). Solo aplica si consumeOnHit esta activo.")]
    [SerializeField] private bool destroyInsteadOfDeactivate = true;

    [Tooltip("Capa(s) que se consideran 'jugador'. Si se deja en Everything, se filtra por el componente PlayerHealth.")]
    [SerializeField] private LayerMask targetLayers = ~0;

    private void OnTriggerEnter2D(Collider2D other)
    {
        TryApplyDamage(other);
    }

    // Algunos objetos (minas, obstaculos solidos) pueden usar colision fisica en vez de trigger.
    private void OnCollisionEnter2D(Collision2D collision)
    {
        TryApplyDamage(collision.collider);
    }

    private void TryApplyDamage(Collider2D other)
    {
        if (((1 << other.gameObject.layer) & targetLayers) == 0) return;

        PlayerHealth playerHealth = other.GetComponent<PlayerHealth>();
        if (playerHealth == null)
        {
            // Por si el collider del jugador esta en un hijo distinto al del PlayerHealth.
            playerHealth = other.GetComponentInParent<PlayerHealth>();
        }

        if (playerHealth == null) return;

        playerHealth.TakeDamage(damageAmount);

        if (consumeOnHit)
        {
            if (destroyInsteadOfDeactivate)
            {
                Destroy(gameObject);
            }
            else
            {
                gameObject.SetActive(false);
            }
        }
    }
}

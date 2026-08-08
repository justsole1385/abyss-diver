using System;
using UnityEngine;

/// <summary>
/// Clase base para todos los enemigos (medusa, triton, pez disparador).
/// Centraliza vida, referencias comunes y el comportamiento al ser derrotado.
/// Las subclases implementan su propio movimiento/ataque (patrulla, cuerpo a cuerpo, disparo).
/// </summary>
[RequireComponent(typeof(Collider2D))]
public class EnemyBase : MonoBehaviour
{
    [Header("Vida del enemigo")]
    [Tooltip("Si es 0 o menos, el enemigo se considera indestructible (no recibe dano del jugador).")]
    [SerializeField] protected int maxHealth = 1;

    [Header("Referencias")]
    [SerializeField] protected Animator animator;
    [SerializeField] protected SpriteRenderer spriteRenderer;

    protected int currentHealth;
    protected Transform playerTransform;
    protected bool isDefeated;

    /// <summary>Se dispara cuando el enemigo es derrotado (para efectos, sonido, puntaje futuro, etc.).</summary>
    public event Action<EnemyBase> OnEnemyDefeated;

    public bool IsDefeated => isDefeated;

    protected virtual void Awake()
    {
        currentHealth = maxHealth;

        if (animator == null)
        {
            animator = GetComponent<Animator>();
        }
        if (spriteRenderer == null)
        {
            spriteRenderer = GetComponent<SpriteRenderer>();
        }
    }

    protected virtual void Start()
    {
        // Cacheamos al jugador una sola vez; MeleeEnemy y ShootingEnemy lo usan para detectar distancia.
        GameObject playerObject = GameObject.FindGameObjectWithTag("Player");
        if (playerObject != null)
        {
            playerTransform = playerObject.transform;
        }
    }

    /// <summary>
    /// Aplica dano al enemigo. Solo relevante si en el futuro el jugador puede atacar
    /// (por ahora la mayoria de enemigos no reciben dano, pero se deja preparado).
    /// </summary>
    public virtual void TakeDamage(int amount = 1)
    {
        if (isDefeated || maxHealth <= 0) return;

        currentHealth -= amount;
        if (currentHealth <= 0)
        {
            Defeat();
        }
    }

    protected virtual void Defeat()
    {
        if (isDefeated) return;

        isDefeated = true;
        OnEnemyDefeated?.Invoke(this);

        // Por defecto se destruye; las subclases pueden sobreescribir para
        // reproducir una animacion de derrota antes de desaparecer.
        Destroy(gameObject);
    }

    /// <summary>Distancia actual al jugador; null si no se encontro el jugador en escena.</summary>
    protected float? DistanceToPlayer()
    {
        if (playerTransform == null) return null;
        return Vector2.Distance(transform.position, playerTransform.position);
    }
}

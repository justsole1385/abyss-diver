using System;
using UnityEngine;

/// <summary>
/// Clase base para todos los enemigos (medusa, triton, pez disparador).
/// Centraliza vida, referencias comunes y el comportamiento al ser derrotado.
/// Las subclases implementan su propio movimiento/ataque.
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

    [Header("Audio")]
[SerializeField] protected AudioClip damageSfx;
[SerializeField, Range(0f, 1f)] protected float damageSfxVolume = 1f;
    protected int currentHealth;
    protected Transform playerTransform;
    protected bool isDefeated;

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
        GameObject playerObject = GameObject.FindGameObjectWithTag("Player");

        if (playerObject != null)
        {
            playerTransform = playerObject.transform;
        }
    }

  public virtual void TakeDamage(int amount = 1)
{
    if (isDefeated || maxHealth <= 0) return;

    currentHealth -= amount;

    SfxPlayer.Play(damageSfx, damageSfxVolume);

    if (currentHealth <= 0)
    {
        Defeat();
    }
}

    /// <summary>
    /// Marca al enemigo como derrotado y dispara el evento una sola vez.
    /// Permite que las subclases reproduzcan una animacion antes de destruirse.
    /// </summary>
    protected bool TryMarkDefeated()
    {
        if (isDefeated) return false;

        isDefeated = true;
        OnEnemyDefeated?.Invoke(this);

        return true;
    }

    protected virtual void Defeat()
    {
        if (!TryMarkDefeated()) return;

        Destroy(gameObject);
    }

    protected float? DistanceToPlayer()
    {
        if (playerTransform == null) return null;

        return Vector2.Distance(transform.position, playerTransform.position);
    }
}
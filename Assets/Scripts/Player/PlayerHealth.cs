using System;
using System.Collections;
using UnityEngine;

/// <summary>
/// Controla las vidas del jugador, la recepcion de dano, la muerte
/// y la invulnerabilidad temporal tras recibir un golpe.
/// </summary>
[RequireComponent(typeof(SpriteRenderer))]
public class PlayerHealth : MonoBehaviour
{
    [Header("Configuracion de vidas")]
    [SerializeField] private int maxLives = 3;

    [Header("Invulnerabilidad")]
    [SerializeField] private float invulnerabilityDuration = 1.5f;
    [SerializeField] private float blinkInterval = 0.1f;

    [Header("Audio")]
[SerializeField] private AudioClip damageSfx;
[SerializeField, Range(0f, 1f)] private float damageSfxVolume = 1f;

    private int currentLives;
    private bool isInvulnerable;
    private SpriteRenderer spriteRenderer;
    private Coroutine invulnerabilityRoutine;

    /// <summary>Se dispara cada vez que el jugador recibe dano (vidas restantes).</summary>
    public event Action<int> OnDamageTaken;

    /// <summary>Se dispara cuando las vidas llegan a 0.</summary>
    public event Action OnPlayerDeath;

    /// <summary>Se dispara cada vez que cambia el numero de vidas (para el HUD).</summary>
    public event Action<int, int> OnLivesChanged; // (vidasActuales, vidasMaximas)

    public int CurrentLives => currentLives;
    public int MaxLives => maxLives;
    public bool IsInvulnerable => isInvulnerable;

    private void Awake()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
        currentLives = maxLives;
    }

    private void Start()
    {
        // Notifica el estado inicial para que el HUD se sincronice al arrancar.
        OnLivesChanged?.Invoke(currentLives, maxLives);
    }

    /// <summary>
    /// Aplica dano al jugador si no esta en periodo de invulnerabilidad.
    /// </summary>
    /// <param name="amount">Cantidad de vidas a restar (por defecto 1).</param>
    public void TakeDamage(int amount = 1)
    {
        if (isInvulnerable || currentLives <= 0) return;

        currentLives = Mathf.Max(0, currentLives - amount);
         SfxPlayer.Play(damageSfx, damageSfxVolume);
        OnDamageTaken?.Invoke(currentLives);
        OnLivesChanged?.Invoke(currentLives, maxLives);

        if (currentLives <= 0)
        {
            Die();
            return;
        }

        if (invulnerabilityRoutine != null)
        {
            StopCoroutine(invulnerabilityRoutine);
        }
        invulnerabilityRoutine = StartCoroutine(InvulnerabilityCoroutine());
    }

    /// <summary>
    /// Restaura una vida sin superar el maximo (util si en el futuro hay pickups de vida).
    /// </summary>
    public void Heal(int amount = 1)
    {
        if (currentLives <= 0) return;

        currentLives = Mathf.Min(maxLives, currentLives + amount);
        OnLivesChanged?.Invoke(currentLives, maxLives);
    }

private void Die()
{
    isInvulnerable = true;

    if (invulnerabilityRoutine != null)
    {
        StopCoroutine(invulnerabilityRoutine);
    }


    OnPlayerDeath?.Invoke();
}

    private IEnumerator InvulnerabilityCoroutine()
    {
        isInvulnerable = true;
        float elapsed = 0f;

        while (elapsed < invulnerabilityDuration)
        {
            spriteRenderer.enabled = !spriteRenderer.enabled;
            yield return new WaitForSeconds(blinkInterval);
            elapsed += blinkInterval;
        }

        spriteRenderer.enabled = true;
        isInvulnerable = false;
        invulnerabilityRoutine = null;
    }
}

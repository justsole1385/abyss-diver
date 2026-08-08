using System;
using UnityEngine;

/// <summary>
/// Mantiene la puerta de salida bloqueada hasta que el jugador alcance
/// la meta de minerales, y dispara la victoria al entrar una vez desbloqueada.
/// No conoce a GameStateManager directamente: expone un evento que este
/// escucha, para no acoplar los dos scripts.
/// </summary>
public class ExitDoor : MonoBehaviour
{
    [Header("Condicion de desbloqueo")]
    [Tooltip("Minerales necesarios para desbloquear la puerta. Ajusta segun la meta del nivel (LevelConfig).")]
    [SerializeField] private int requiredMinerals = 5;

    [Header("Animacion")]
    [SerializeField] private Animator animator;
    private static readonly int UnlockedBool = Animator.StringToHash("Unlocked");

    private bool isUnlocked;

    /// <summary>Se dispara cuando el jugador entra por la puerta ya desbloqueada.</summary>
    public event Action OnVictoryTriggered;

    private void Awake()
    {
        if (animator == null)
        {
            animator = GetComponent<Animator>();
        }
    }

    private void OnEnable()
    {
        if (ScoreManager.Instance != null)
        {
            ScoreManager.Instance.OnMineralsChanged += HandleMineralsChanged;
            // Por si ya se cumplio la meta antes de que esta puerta se activara.
            HandleMineralsChanged(ScoreManager.Instance.MineralsCollected);
        }
    }

    private void OnDisable()
    {
        if (ScoreManager.Instance != null)
        {
            ScoreManager.Instance.OnMineralsChanged -= HandleMineralsChanged;
        }
    }

    private void HandleMineralsChanged(int mineralsCollected)
    {
        if (isUnlocked) return;
        if (mineralsCollected < requiredMinerals) return;

        isUnlocked = true;
        if (animator != null)
        {
            animator.SetBool(UnlockedBool, true);
        }
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (!isUnlocked) return;
        if (!other.CompareTag("Player")) return;

        OnVictoryTriggered?.Invoke();
    }
}

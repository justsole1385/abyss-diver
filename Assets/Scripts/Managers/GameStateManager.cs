using UnityEngine;

/// <summary>
/// Coordina los estados Playing, Victory y GameOver.
/// Escucha eventos de OxygenController (oxígeno agotado),
/// PlayerHealth (muerte) y ExitDoor / Boss (victoria).
/// Detiene la partida y muestra la pantalla correspondiente.
/// </summary>
public class GameStateManager : MonoBehaviour
{
    private enum GameState
    {
        Playing,
        Victory,
        GameOver
    }

    [Header("Referencias del nivel")]
    [Tooltip("PlayerHealth no es singleton: arrastra la instancia del jugador de esta escena.")]
    [SerializeField] private PlayerHealth playerHealth;

    [SerializeField] private ExitDoor exitDoor;

    [Header("Paneles de UI")]
    [SerializeField] private GameObject victoryPanel;
    [SerializeField] private GameObject gameOverPanel;

    [Header("Efectos de Sonido")]
    [SerializeField] private AudioClip victorySFX;
    [SerializeField] private AudioClip gameOverSFX;

    [SerializeField]
    [Range(0f, 1f)]
    private float sfxVolume = 1f;

    private GameState currentState = GameState.Playing;

    private AudioSource audioSource;
    private OxygenController oxygenController;

    private void Awake()
    {
        // Obtener o crear AudioSource para los SFX de victoria y derrota.
        audioSource = GetComponent<AudioSource>();

        if (audioSource == null)
        {
            audioSource = gameObject.AddComponent<AudioSource>();
        }

        audioSource.playOnAwake = false;
        audioSource.spatialBlend = 0f;

        // Obtener OxygenController directamente desde el mismo objeto
        // donde está PlayerHealth.
        // Esto evita depender del orden de inicialización del singleton.
        if (playerHealth != null)
        {
            oxygenController = playerHealth.GetComponent<OxygenController>();
        }

        if (oxygenController == null)
        {
            Debug.LogError(
                "GameStateManager: No se encontró OxygenController en el objeto del PlayerHealth.",
                this
            );
        }
    }

    private void OnEnable()
    {
        if (oxygenController != null)
        {
            oxygenController.OnOxygenDepleted += HandleGameOver;
        }

        if (playerHealth != null)
        {
            playerHealth.OnPlayerDeath += HandleGameOver;
        }

        if (exitDoor != null)
        {
            exitDoor.OnVictoryTriggered += HandleVictory;
        }
    }

    private void OnDisable()
    {
        if (oxygenController != null)
        {
            oxygenController.OnOxygenDepleted -= HandleGameOver;
        }

        if (playerHealth != null)
        {
            playerHealth.OnPlayerDeath -= HandleGameOver;
        }

        if (exitDoor != null)
        {
            exitDoor.OnVictoryTriggered -= HandleVictory;
        }
    }

    /// <summary>
    /// Permite activar la victoria desde fuentes externas,
    /// como al derrotar al jefe del Nivel 3.
    /// </summary>
    public void TriggerVictory()
    {
        HandleVictory();
    }

    private void HandleGameOver()
    {
        if (currentState != GameState.Playing)
        {
            return;
        }

        currentState = GameState.GameOver;

        PlaySFX(gameOverSFX);

        FinishGame(gameOverPanel);
    }

    private void HandleVictory()
    {
        if (currentState != GameState.Playing)
        {
            return;
        }

        currentState = GameState.Victory;

        PlaySFX(victorySFX);

        FinishGame(victoryPanel);
    }

    private void PlaySFX(AudioClip clip)
    {
        if (clip != null && audioSource != null)
        {
            audioSource.PlayOneShot(clip, sfxVolume);
        }
    }

    private void FinishGame(GameObject panelToShow)
    {
        int finalScore =
            ScoreManager.Instance != null
                ? ScoreManager.Instance.CurrentScore
                : 0;

        HighScoreManager.TrySetHighScore(finalScore);

        if (panelToShow != null)
        {
            panelToShow.SetActive(true);
        }

        Time.timeScale = 0f;
    }
}
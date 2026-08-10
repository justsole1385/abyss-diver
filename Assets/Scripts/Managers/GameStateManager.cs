using UnityEngine;

/// <summary>
/// Coordina los estados Playing, Victory y GameOver. Escucha eventos de
/// OxygenController (oxigeno agotado), PlayerHealth (muerte) y ExitDoor / Boss
/// (victoria), detiene la partida y muestra la pantalla correspondiente.
/// </summary>
public class GameStateManager : MonoBehaviour
{
    private enum GameState { Playing, Victory, GameOver }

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
    [SerializeField] [Range(0f, 1f)] private float sfxVolume = 1f;

    private GameState currentState = GameState.Playing;
    private AudioSource audioSource;

    private void Awake()
    {
        // Obtener o crear el componente AudioSource en este GameObject
        audioSource = GetComponent<AudioSource>();
        if (audioSource == null)
        {
            audioSource = gameObject.AddComponent<AudioSource>();
        }
        
        // Desactivar Play On Awake para que no suene al cargar la escena
        audioSource.playOnAwake = false;
    }

    private void OnEnable()
    {
        if (OxygenController.Instance != null)
        {
            OxygenController.Instance.OnOxygenDepleted += HandleGameOver;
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
        if (OxygenController.Instance != null)
        {
            OxygenController.Instance.OnOxygenDepleted -= HandleGameOver;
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
    /// Permite activar la victoria desde fuentes externas (como al derrotar al Jefe en Nivel 3).
    /// </summary>
    public void TriggerVictory()
    {
        HandleVictory();
    }

    private void HandleGameOver()
    {
        if (currentState != GameState.Playing) return;

        currentState = GameState.GameOver;
        PlaySFX(gameOverSFX);
        FinishGame(gameOverPanel);
    }

    private void HandleVictory()
    {
        if (currentState != GameState.Playing) return;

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
        int finalScore = ScoreManager.Instance != null ? ScoreManager.Instance.CurrentScore : 0;
        HighScoreManager.TrySetHighScore(finalScore);

        if (panelToShow != null)
        {
            panelToShow.SetActive(true);
        }

        Time.timeScale = 0f; 
    }
}
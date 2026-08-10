using UnityEngine;

/// <summary>
/// Coordina los estados Playing, Victory y GameOver. Escucha eventos de
/// OxygenController (oxigeno agotado), PlayerHealth (muerte) y ExitDoor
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

    private GameState currentState = GameState.Playing;

    private OxygenController subscribedOxygenController;

    private void OnEnable()
    {
        TrySubscribeToOxygen();

        if (playerHealth != null)
        {
            playerHealth.OnPlayerDeath += HandleGameOver;
        }

        if (exitDoor != null)
        {
            exitDoor.OnVictoryTriggered += HandleVictory;
        }
    }

    private void Update()
    {
        TrySubscribeToOxygen();
    }

    private void OnDisable()
    {
        UnsubscribeFromOxygen();

        if (playerHealth != null)
        {
            playerHealth.OnPlayerDeath -= HandleGameOver;
        }

        if (exitDoor != null)
        {
            exitDoor.OnVictoryTriggered -= HandleVictory;
        }
    }

    private void TrySubscribeToOxygen()
    {
        OxygenController oxygenController = OxygenController.Instance;

        if (oxygenController == null ||
            oxygenController == subscribedOxygenController)
        {
            return;
        }

        UnsubscribeFromOxygen();

        subscribedOxygenController = oxygenController;
        subscribedOxygenController.OnOxygenDepleted += HandleGameOver;
    }

    private void UnsubscribeFromOxygen()
    {
        if (subscribedOxygenController == null)
        {
            return;
        }

        subscribedOxygenController.OnOxygenDepleted -= HandleGameOver;
        subscribedOxygenController = null;
    }

    /// <summary>
    /// Permite activar la victoria desde fuentes externas,
    /// como al derrotar al jefe de Nivel 3.
    /// </summary>
    public void TriggerVictory()
    {
        HandleVictory();
    }

    private void HandleGameOver()
    {
        if (currentState != GameState.Playing) return;

        currentState = GameState.GameOver;
        FinishGame(gameOverPanel);
    }

    private void HandleVictory()
    {
        if (currentState != GameState.Playing) return;

        currentState = GameState.Victory;
        FinishGame(victoryPanel);
    }

    private void FinishGame(GameObject panelToShow)
    {
        int finalScore = ScoreManager.Instance != null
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
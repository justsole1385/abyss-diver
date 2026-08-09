using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Actualiza visualmente el HUD de oxigeno y vidas.
/// No controla logica de gameplay: solo escucha a
/// OxygenController y PlayerHealth.
/// </summary>
public class HudController : MonoBehaviour
{
    [Header("Oxigeno")]
    [SerializeField] private Image oxygenFill;

    [Header("Vidas")]
    [SerializeField] private Image[] hearts;
    [SerializeField] private Sprite heartFull;
    [SerializeField] private Sprite heartEmpty;

    [Header("Puntuacion")]
    [SerializeField] private Text scoreText;
    [SerializeField] private Text mineralsText;
    [SerializeField] private int mineralGoal = 7;

    private OxygenController oxygenController;
    private PlayerHealth playerHealth;
    
    private bool oxygenSubscribed;
    private bool livesSubscribed;
    private bool scoreSubscribed;
private ScoreManager scoreManager;

private void OnEnable()
    {
        SubscribeToControllers();
    }

private void OnDisable()
    {
        if (oxygenSubscribed && oxygenController != null)
        {
            oxygenController.OnOxygenChanged -= UpdateOxygenUI;
            oxygenSubscribed = false;
        }

        if (livesSubscribed && playerHealth != null)
        {
            playerHealth.OnLivesChanged -= UpdateLivesUI;
            livesSubscribed = false;
        }

        if (scoreSubscribed && scoreManager != null)
        {
            scoreManager.OnScoreChanged -= UpdateScoreUI;
            scoreManager.OnMineralsChanged -= UpdateMineralsUI;
            scoreSubscribed = false;
        }
    }

    private void Start()
    {
        SubscribeToControllers();
    }

    private void SubscribeToControllers()
    {
        if (!oxygenSubscribed)
        {
            oxygenController = OxygenController.Instance;
            if (oxygenController != null)
            {
                oxygenController.OnOxygenChanged += UpdateOxygenUI;
                oxygenSubscribed = true;
                UpdateOxygenUI(
                    oxygenController.CurrentOxygen,
                    oxygenController.MaxOxygen
                );
            }
            else
            {
                Debug.LogError(
                    "HudController: no se encontro OxygenController.Instance."
                );
            }
        }

        if (!livesSubscribed)
        {
            GameObject playerObject =
                GameObject.FindGameObjectWithTag("Player");

            playerHealth = playerObject != null
                ? playerObject.GetComponent<PlayerHealth>()
                : null;

            if (playerHealth != null)
            {
                playerHealth.OnLivesChanged += UpdateLivesUI;
                livesSubscribed = true;
                UpdateLivesUI(
                    playerHealth.CurrentLives,
                    playerHealth.MaxLives
                );
            }
            else
            {
                Debug.LogError(
                    "HudController: no se encontro PlayerHealth en el jugador."
                );
            }
        }

        if (!scoreSubscribed)
        {
            scoreManager = ScoreManager.Instance;
            if (scoreManager != null)
            {
                scoreManager.OnScoreChanged += UpdateScoreUI;
                scoreManager.OnMineralsChanged += UpdateMineralsUI;
                scoreSubscribed = true;
                UpdateScoreUI(scoreManager.CurrentScore);
                UpdateMineralsUI(scoreManager.MineralsCollected);
            }
            else
            {
                Debug.LogError(
                    "HudController: no se encontro ScoreManager.Instance."
                );
            }
        }
    }

    private void UpdateScoreUI(int score)
    {
        if (scoreText != null)
        {
            scoreText.text = "SCORE " + score;
        }
    }

    private void UpdateMineralsUI(int minerals)
    {
        if (mineralsText != null)
        {
            mineralsText.text =
                "MINERALS " + minerals + " / " + mineralGoal;
        }
    }

    private void UpdateOxygenUI(float currentOxygen, float maxOxygen)
    {
        if (oxygenFill == null || maxOxygen <= 0f)
        {
            return;
        }

        oxygenFill.fillAmount =
            Mathf.Clamp01(currentOxygen / maxOxygen);
    }

    private void UpdateLivesUI(int currentLives, int maxLives)
    {
        if (hearts == null)
        {
            return;
        }

        for (int i = 0; i < hearts.Length; i++)
        {
            if (hearts[i] == null)
            {
                continue;
            }

            // Ejemplo:
            // maxLives = 2 → Heart3 desaparece.
            bool slotExists = i < maxLives;

            hearts[i].gameObject.SetActive(slotExists);

            if (slotExists)
            {
                hearts[i].sprite =
                    i < currentLives
                        ? heartFull
                        : heartEmpty;
            }
        }
    }
}
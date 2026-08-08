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

    private OxygenController oxygenController;
    private PlayerHealth playerHealth;

    private void Start()
    {
        // OxygenController usa Singleton.
        oxygenController = OxygenController.Instance;

        // PlayerHealth no es Singleton, por eso buscamos
        // al jugador de la escena mediante su Tag.
        GameObject playerObject = GameObject.FindGameObjectWithTag("Player");

        if (playerObject != null)
        {
            playerHealth = playerObject.GetComponent<PlayerHealth>();
        }

        // OXIGENO
        if (oxygenController != null)
        {
            oxygenController.OnOxygenChanged += UpdateOxygenUI;

            // Sincroniza el HUD inmediatamente.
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

        // VIDAS
        if (playerHealth != null)
        {
            playerHealth.OnLivesChanged += UpdateLivesUI;

            // Sincroniza el HUD inmediatamente.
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

    private void OnDestroy()
    {
        if (oxygenController != null)
        {
            oxygenController.OnOxygenChanged -= UpdateOxygenUI;
        }

        if (playerHealth != null)
        {
            playerHealth.OnLivesChanged -= UpdateLivesUI;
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
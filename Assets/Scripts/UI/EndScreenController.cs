using UnityEngine;
using UnityEngine.SceneManagement;

/// <summary>
/// Controla los botones de las pantallas de victoria y Game Over:
/// reiniciar el nivel actual, ir a seleccion de niveles o volver al menu.
/// No depende de GameStateManager: este solo activa/desactiva el panel
/// que contiene estos botones; los botones llaman a estos metodos
/// directamente desde el Inspector (OnClick).
/// </summary>
public class EndScreenController : MonoBehaviour
{
    [Header("Nombres de escenas")]
    [SerializeField] private string levelSelectSceneName = "SeleccionNiveles";
    [SerializeField] private string mainMenuSceneName = "MenuPrincipal";

    /// <summary>Recarga la escena actual (reintentar el mismo nivel).</summary>
    public void RestartLevel()
    {
        Time.timeScale = 1f; // por si el juego estaba pausado al mostrar la pantalla
        Scene currentScene = SceneManager.GetActiveScene();
        SceneManager.LoadScene(currentScene.buildIndex);
    }

    /// <summary>Va a la pantalla de seleccion de niveles.</summary>
    public void GoToLevelSelect()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(levelSelectSceneName);
    }

    /// <summary>Va al menu principal.</summary>
    public void GoToMainMenu()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(mainMenuSceneName);
    }

    /// <summary>Carga un nivel especifico por nombre de escena (para botones de nivel individual).</summary>
    public void LoadLevelByName(string sceneName)
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(sceneName);
    }
}

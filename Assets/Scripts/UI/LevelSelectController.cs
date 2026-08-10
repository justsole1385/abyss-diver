using UnityEngine;
using UnityEngine.SceneManagement;

public class LevelSelectController : MonoBehaviour
{
    public void LoadLevel1()
    {
        SceneManager.LoadScene("Nivel1_Xavier");
    }

    public void LoadLevel2()
    {
        SceneManager.LoadScene("Nivel2_Justin");
    }

    public void BackToMenu()
    {
        SceneManager.LoadScene("MenuPrincipal");
    }
}

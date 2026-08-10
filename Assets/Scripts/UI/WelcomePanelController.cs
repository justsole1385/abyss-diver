using UnityEngine;

public class WelcomePanelController : MonoBehaviour
{
    private void Start()
    {
        if (gameObject.activeInHierarchy)
        {
            Time.timeScale = 0f;
        }
    }

    public void StartGame()
    {
        Time.timeScale = 1f;
        gameObject.SetActive(false);
    }
}

using UnityEngine;
using UnityEngine.SceneManagement;

[RequireComponent(typeof(AudioSource))]
public sealed class MenuMusicPersistence : MonoBehaviour
{
    private const string MenuScene = "MenuPrincipal";
    private const string LevelSelectScene = "SeleccionNiveles";

    private AudioSource musicSource;

private void Awake()
    {
        musicSource = GetComponent<AudioSource>();

        if (FindObjectsByType<MenuMusicPersistence>(FindObjectsInactive.Exclude, FindObjectsSortMode.None).Length > 1)
        {
            Destroy(gameObject);
            return;
        }

        DontDestroyOnLoad(gameObject);
    }

    private void OnEnable()
    {
        SceneManager.sceneLoaded += HandleSceneLoaded;
    }

    private void OnDisable()
    {
        SceneManager.sceneLoaded -= HandleSceneLoaded;
    }

private void HandleSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        if (scene.name == MenuScene || scene.name == LevelSelectScene)
            return;

        if (musicSource != null)
            musicSource.Stop();

        gameObject.SetActive(false);
        Destroy(gameObject);
    }
}
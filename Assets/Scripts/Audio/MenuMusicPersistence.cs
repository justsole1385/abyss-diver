using UnityEngine;
using UnityEngine.SceneManagement;

[RequireComponent(typeof(AudioSource))]
[DefaultExecutionOrder(-1000)]
public sealed class MenuMusicPersistence : MonoBehaviour
{
    private const string MenuScene = "MenuPrincipal";
    private const string LevelSelectScene = "SeleccionNiveles";

    private static MenuMusicPersistence instance;

    private AudioSource musicSource;

    private void Awake()
    {
        // Evitar que puedan existir dos músicas persistentes del menú.
        if (instance != null && instance != this)
        {
            Destroy(gameObject);
            return;
        }

        instance = this;

        musicSource = GetComponent<AudioSource>();

        DontDestroyOnLoad(gameObject);

        // Escuchar cualquier cambio de escena activa.
        SceneManager.activeSceneChanged += HandleActiveSceneChanged;
    }

    private void Start()
    {
        // Comprobación adicional por seguridad en builds.
        ValidateScene(SceneManager.GetActiveScene());
    }

    private void HandleActiveSceneChanged(Scene previousScene, Scene newScene)
    {
        ValidateScene(newScene);
    }

    private void ValidateScene(Scene scene)
    {
        // La música del menú solamente puede existir en estas dos escenas.
        if (scene.name == MenuScene || scene.name == LevelSelectScene)
        {
            return;
        }

        StopAndDestroy();
    }

    private void StopAndDestroy()
    {
        if (musicSource != null)
        {
            musicSource.Stop();
            musicSource.clip = null;
        }

        Destroy(gameObject);
    }

    private void OnDestroy()
    {
        SceneManager.activeSceneChanged -= HandleActiveSceneChanged;

        if (instance == this)
        {
            instance = null;
        }
    }
}
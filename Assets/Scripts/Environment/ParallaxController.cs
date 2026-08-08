using UnityEngine;

/// <summary>
/// Mueve una capa de fondo a una fraccion de la velocidad de la camara,
/// generando el efecto parallax. Se agrega una instancia por capa
/// (por ejemplo, una en cada hijo de ParallaxBackground).
/// </summary>
public class ParallaxController : MonoBehaviour
{
    [Header("Referencia")]
    [SerializeField] private Transform cameraTransform;

    [Header("Velocidad de la capa")]
    [Tooltip("0 = no se mueve (muy lejano), 1 = se mueve igual que la camara (muy cercano).")]
    [Range(0f, 1f)]
    [SerializeField] private float parallaxFactor = 0.5f;

    private Vector3 lastCameraPosition;
    private float textureUnitSizeX; // ancho de la capa, para loop infinito opcional

    private void Awake()
    {
        if (cameraTransform == null && Camera.main != null)
        {
            cameraTransform = Camera.main.transform;
        }
    }

    private void Start()
    {
        if (cameraTransform != null)
        {
            lastCameraPosition = cameraTransform.position;
        }

        SpriteRenderer spriteRenderer = GetComponent<SpriteRenderer>();
        if (spriteRenderer != null)
        {
            textureUnitSizeX = spriteRenderer.sprite.bounds.size.x;
        }
    }

    private void LateUpdate()
    {
        if (cameraTransform == null) return;

        Vector3 deltaMovement = cameraTransform.position - lastCameraPosition;
        transform.position += new Vector3(deltaMovement.x * parallaxFactor, deltaMovement.y * parallaxFactor, 0f);
        lastCameraPosition = cameraTransform.position;
    }
}

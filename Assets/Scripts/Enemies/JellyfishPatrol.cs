using UnityEngine;

/// <summary>
/// Controla el movimiento de la medusa: patrulla horizontal simple combinada
/// con un balanceo vertical sinusoidal (flota). No detecta ni ataca al jugador;
/// el dano por contacto lo maneja el componente DamageSource del mismo prefab.
/// La animacion es solo idle (5 frames en loop), no requiere triggers.
/// </summary>
public class JellyfishPatrol : MonoBehaviour
{
    [Header("Patrulla horizontal")]
    [SerializeField] private float patrolDistance = 2f;
    [SerializeField] private float patrolSpeed = 0.5f;

    [Header("Balanceo vertical (flote)")]
    [SerializeField] private float bobAmplitude = 0.3f;
    [SerializeField] private float bobFrequency = 1f;

    private Vector2 startPosition;
    private float patrolTimer;

    private void Awake()
    {
        startPosition = transform.position;
    }

    private void Update()
    {
        patrolTimer += Time.deltaTime;

        // Movimiento horizontal tipo ping-pong usando una onda seno.
        float horizontalOffset = Mathf.Sin(patrolTimer * patrolSpeed) * patrolDistance;

        // Balanceo vertical independiente, mas rapido para simular flote.
        float verticalOffset = Mathf.Sin(patrolTimer * bobFrequency * Mathf.PI) * bobAmplitude;

        Vector2 newPosition = startPosition + new Vector2(horizontalOffset, verticalOffset);
        transform.position = newPosition;
    }

    // Util para depuracion: dibuja el rango de patrulla en el editor.
    private void OnDrawGizmosSelected()
    {
        Vector3 center = Application.isPlaying ? (Vector3)startPosition : transform.position;
        Gizmos.color = Color.magenta;
        Gizmos.DrawLine(center + Vector3.left * patrolDistance, center + Vector3.right * patrolDistance);
    }
}

using System;
using UnityEngine;

public class OxygenController : MonoBehaviour
{
    public static OxygenController Instance { get; private set; }

    [Header("Configuración de Oxígeno")]
    [SerializeField] private float maxOxygen = 100f;
    [SerializeField] private float drainRate = 5f; // Oxígeno consumido por segundo

    private float currentOxygen;
    private bool isDepleted = false;

    public event Action<float, float> OnOxygenChanged; // Pasa (oxígenoActual, oxígenoMáximo)
    public event Action OnOxygenDepleted;               // Se dispara cuando llega a 0

    public float CurrentOxygen => currentOxygen;
    public float MaxOxygen => maxOxygen;

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        }
        else
        {
            Destroy(gameObject);
        }
    }

    private void Start()
    {
        currentOxygen = maxOxygen;
        OnOxygenChanged?.Invoke(currentOxygen, maxOxygen);
    }

    private void Update()
    {
        if (isDepleted) return;

        // Drenar oxígeno por segundo
        currentOxygen -= drainRate * Time.deltaTime;
        currentOxygen = Mathf.Clamp(currentOxygen, 0f, maxOxygen);

        OnOxygenChanged?.Invoke(currentOxygen, maxOxygen);

        // Detectar si el oxígeno se agotó
        if (currentOxygen <= 0f && !isDepleted)
        {
            isDepleted = true;
            OnOxygenDepleted?.Invoke();
            Debug.Log("<color=red>¡Oxígeno agotado! Condición de derrota activada.</color>");
        }
    }

    /// <summary>
    /// Recarga la cantidad indicada de oxígeno sin superar el máximo.
    /// </summary>
    public void AddOxygen(float amount)
    {
        if (isDepleted) return;

        currentOxygen += amount;
        currentOxygen = Mathf.Clamp(currentOxygen, 0f, maxOxygen);
        OnOxygenChanged?.Invoke(currentOxygen, maxOxygen);
    }

    /// <summary>
    /// Permite inicializar el oxígeno desde un ScriptableObject de nivel (LevelConfig).
    /// </summary>
    public void Initialize(float newMaxOxygen, float newDrainRate)
    {
        maxOxygen = newMaxOxygen;
        drainRate = newDrainRate;
        currentOxygen = maxOxygen;
        isDepleted = false;
        OnOxygenChanged?.Invoke(currentOxygen, maxOxygen);
    }
}
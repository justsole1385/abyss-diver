using UnityEngine;

public class OxygenPickup : Collectible
{
    [Header("Configuración de Oxígeno")]
    [SerializeField] private float oxygenAmount = 25f;

    protected override void OnCollect(GameObject player)
    {
        if (player.TryGetComponent<OxygenController>(out var oxygenController))
        {
            oxygenController.AddOxygen(oxygenAmount);
            Debug.Log($"Tanque recolectado! Oxígeno recuperado: +{oxygenAmount}");
        }
    }
}
using UnityEngine;

public class MineralCollectible : Collectible
{
    [Header("Configuración de Mineral")]
    [SerializeField] private int scoreValue = 100;
    [SerializeField] private int mineralValue = 1;

    protected override void OnCollect(GameObject player)
    {
        if (ScoreManager.Instance != null)
        {
            ScoreManager.Instance.AddScore(scoreValue);
            ScoreManager.Instance.AddMineral(mineralValue);
            Debug.Log($"Mineral recolectado! Puntaje: {ScoreManager.Instance.CurrentScore}");
        }
    }
}
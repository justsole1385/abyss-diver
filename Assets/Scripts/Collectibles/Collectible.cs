using UnityEngine;

[RequireComponent(typeof(Collider2D))]
public abstract class Collectible : MonoBehaviour
{
    [Header("Efecto de Audio (Opcional)")]
    [SerializeField] private AudioClip collectSound;

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            OnCollect(collision.gameObject);

            if (collectSound != null)
            {
                SfxPlayer.Play(collectSound);
            }

            Destroy(gameObject);
        }
    }

    protected abstract void OnCollect(GameObject player);
}
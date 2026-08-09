using UnityEngine;

public class OffscreenDestroyer : MonoBehaviour
{
    private void OnTriggerExit2D(Collider2D collision)
    {
        
        if (collision.CompareTag("Collectible") || collision.CompareTag("DynamicObject"))
        {
            Destroy(collision.gameObject);
        }
    }
}
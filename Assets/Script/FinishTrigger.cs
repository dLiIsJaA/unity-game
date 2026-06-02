using UnityEngine;

public class FinishTrigger : MonoBehaviour
{
    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            // Hancurkan player
            Destroy(other.gameObject);

            // Optional: hancurkan finish juga
            // Destroy(gameObject);
        }
    }
}
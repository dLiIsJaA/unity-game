using UnityEngine;

public class CoinPickup : MonoBehaviour
{
    private AudioSource audioSource;
    private SpriteRenderer spriteRenderer;
    private Collider2D col;

    void Start()
    {
        audioSource = GetComponent<AudioSource>();
        spriteRenderer = GetComponent<SpriteRenderer>();
        col = GetComponent<Collider2D>();
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            CoinManager.instance.AddCoin(); // tambah coin

            spriteRenderer.enabled = false;
            col.enabled = false;
            audioSource.Play();
            Destroy(gameObject, audioSource.clip.length);
        }
    }
}
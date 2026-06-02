using UnityEngine;

public class PlayerCollect : MonoBehaviour
{
    public AudioSource audioSource;
    public AudioClip coinSound;

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Coin"))
        {
            collision.gameObject.SetActive(false); // koin langsung hilang
            audioSource.PlayOneShot(coinSound);
            Destroy(collision.gameObject, 0.2f); // kasih delay biar sound aman
        }
    }
}
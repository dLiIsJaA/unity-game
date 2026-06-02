using UnityEngine;

public class PlayerRespawn : MonoBehaviour
{
    [SerializeField] private Transform respawnPoint;
    private Rigidbody2D rb;
    private bool isRespawning = false;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        // debug biar ketahuan ke-detect atau tidak
        Debug.Log("Trigger kena: " + collision.tag);

        if (collision.CompareTag("Water") && !isRespawning)
        {
            StartCoroutine(RespawnCoroutine());
        }
    }

    private System.Collections.IEnumerator RespawnCoroutine()
    {
        isRespawning = true;

        // stop gerakan
        if (rb != null)
        {
            rb.linearVelocity = Vector2.zero;
            rb.angularVelocity = 0f;
        }

        // sedikit delay biar tidak glitch (opsional)
        yield return new WaitForSeconds(0.1f);

        // pindahkan ke respawn point
        transform.position = respawnPoint.position;

        // delay kecil supaya tidak langsung ke-trigger lagi
        yield return new WaitForSeconds(0.2f);

        isRespawning = false;
    }
}
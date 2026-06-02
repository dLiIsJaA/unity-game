using UnityEngine;

public class Water : MonoBehaviour
{
    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            HealthManager.instance.TakeDamage();
            // respawn player ke posisi awal
            other.transform.position = new Vector3(0, 0, 0); // ganti sesuai posisi spawn kamu
        }
    }
}
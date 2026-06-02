using UnityEngine;
using System.Collections;

public class Finish : MonoBehaviour
{
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            StartCoroutine(FinishGame(collision.gameObject));
        }
    }

    IEnumerator FinishGame(GameObject player)
    {
        yield return new WaitForSeconds(0.5f);
        Destroy(player);
        Time.timeScale = 0f;
    }
}
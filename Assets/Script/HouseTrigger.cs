using UnityEngine;

public class HouseTrigger : MonoBehaviour
{
    public GameObject levelCompletePanel;

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            levelCompletePanel.SetActive(true);
            Time.timeScale = 0f;
        }
    }
}
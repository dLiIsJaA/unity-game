using UnityEngine;
using UnityEngine.SceneManagement;

public class LevelEvent : MonoBehaviour
{
    public void LoadLevel(int level)
    {
        SceneManager.LoadScene("level" + level);
    }
}
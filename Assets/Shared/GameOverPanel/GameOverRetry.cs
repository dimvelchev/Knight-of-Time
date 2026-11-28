using UnityEngine;
using UnityEngine.SceneManagement;

public class GameOverRetry : MonoBehaviour
{
    public void Retry()
    {
        Scene scene = SceneManager.GetActiveScene();
        if (scene.buildIndex < 0)
        {
            Debug.LogError("Add the current scene to Build Profiles before using Retry.");
            return;
        }
        Time.timeScale = 1f;
        SceneManager.LoadScene(scene.buildIndex);
    }
}

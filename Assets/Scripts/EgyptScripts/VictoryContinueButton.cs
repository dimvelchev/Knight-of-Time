
using UnityEngine;
using UnityEngine.SceneManagement;

public class VictoryContinueButton : MonoBehaviour
{
    [Header("Next Level")]
    [SerializeField] private string nextSceneName;

    public void ContinueToNextLevel()
    {
        if (string.IsNullOrEmpty(nextSceneName))
        {
            Debug.LogError("Next Scene Name is missing!");
            return;
        }

        if (!Application.CanStreamedLevelBeLoaded(nextSceneName))
        {
            Debug.LogError("Scene not found in Build Profiles: " + nextSceneName);
            return;
        }

        Debug.Log("Loading next level: " + nextSceneName);

        SceneManager.LoadScene(nextSceneName);
    }
}

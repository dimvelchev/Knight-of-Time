
using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenuController : MonoBehaviour
{
    [Header("Level Settings")]
    [SerializeField] private string firstLevelName = "EgyptLevel";

    public void PlayGame()
    {
        Time.timeScale = 1f;

        SceneManager.LoadScene(firstLevelName);
    }

    public void QuitGame()
    {
        Application.Quit();

        Debug.Log("Game Closed!");
    }
}

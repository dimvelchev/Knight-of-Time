using UnityEngine;
using UnityEngine.SceneManagement;

public class EgyptVictoryButton : MonoBehaviour
{
    [SerializeField] private GameObject victoryPanel;

    public void ContinueToNextLevel()
    {
        if (victoryPanel != null)
            victoryPanel.SetActive(false);

        SceneManager.LoadScene("VikingLevel");
    }
}
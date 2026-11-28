
using UnityEngine;

#if ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem;
#endif

public class PauseMenuController : MonoBehaviour
{
    [Header("Pause Menu")]
    [SerializeField] private GameObject pauseMenu;

    [Header("Level Manager")]
    [SerializeField] private VikingsLevelManager levelManager;

    private bool isPaused;

    public bool IsPaused => isPaused;

    private void Start()
    {
        isPaused = false;

        if (pauseMenu != null)
            pauseMenu.SetActive(false);

        Time.timeScale = 1f;
    }

    private void Update()
    {
        if (EscapePressed())
        {
            TogglePause();
        }
    }

    private bool EscapePressed()
    {
#if ENABLE_INPUT_SYSTEM
        return Keyboard.current != null &&
               Keyboard.current.escapeKey.wasPressedThisFrame;
#else
        return Input.GetKeyDown(KeyCode.Escape);
#endif
    }

    public void TogglePause()
    {
        if (levelManager != null &&
            !levelManager.IsPlaying)
            return;

        if (isPaused)
            ResumeGame();
        else
            PauseGame();
    }


    public void PauseGame()
    {
        if (isPaused || pauseMenu == null)
            return;

        if (pauseMenu.transform.parent != null)
            pauseMenu.transform.parent.SetAsLastSibling();

        pauseMenu.SetActive(true);

        isPaused = true;
        Time.timeScale = 0f;

        Debug.Log("GAME PAUSED");
    }


    public void ResumeGame()
    {
        if (!isPaused)
            return;

        isPaused = false;

        pauseMenu.SetActive(false);

        Time.timeScale = 1f;

        Debug.Log("Game Resumed!");
    }
}

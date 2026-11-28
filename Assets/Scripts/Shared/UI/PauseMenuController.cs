using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.InputSystem;

public class PauseMenuController : MonoBehaviour
{
    [Header("Panels")]
    [SerializeField] private ControlsPanelController pausePanel;
    [SerializeField] private ControlsPanelController controlsPanel;
    [SerializeField] private ControlsPanelController settingsPanel;

    [Header("Scene Settings")]
    [SerializeField] private string mainMenuScene = "MainMenu";

    public static bool IsPaused { get; private set; }

    private bool isTransitioning;
    private float previousTimeScale = 1f;

    private void Awake()
    {
        pausePanel.gameObject.SetActive(false);
        controlsPanel.gameObject.SetActive(false);
        settingsPanel.gameObject.SetActive(false);
    }

    private void Update()
    {
        if (isTransitioning)
            return;

        if (Keyboard.current != null &&
            Keyboard.current.escapeKey.wasPressedThisFrame)
        {
            if (settingsPanel.gameObject.activeSelf)
            {
                settingsPanel.ClosePanel();
            }
            else if (controlsPanel.gameObject.activeSelf)
            {
                controlsPanel.ClosePanel();
            }
            else if (IsPaused)
            {
                ContinueGame();
            }
            else
            {
                PauseGame();
            }
        }
    }

    public void PauseGame()
    {
        if (IsPaused || isTransitioning)
            return;

        previousTimeScale = Time.timeScale;
        IsPaused = true;
        Time.timeScale = 0f;

        pausePanel.OpenPanel();
    }

    public void ContinueGame()
    {
        if (!IsPaused || isTransitioning)
            return;

        if (controlsPanel.gameObject.activeSelf ||
            settingsPanel.gameObject.activeSelf)
            return;

        StartCoroutine(ResumeAfterAnimation());
    }

    private IEnumerator ResumeAfterAnimation()
    {
        isTransitioning = true;

        pausePanel.ClosePanel();

        yield return new WaitUntil(
            () => !pausePanel.gameObject.activeSelf
        );

        Time.timeScale = previousTimeScale;
        IsPaused = false;
        isTransitioning = false;
    }

    public void OpenControls()
    {
        if (!IsPaused || isTransitioning)
            return;

        if (controlsPanel.gameObject.activeSelf ||
            settingsPanel.gameObject.activeSelf)
            return;

        controlsPanel.OpenPanel();
    }

    public void OpenSettings()
    {
        if (!IsPaused || isTransitioning)
            return;

        if (controlsPanel.gameObject.activeSelf ||
            settingsPanel.gameObject.activeSelf)
            return;

        settingsPanel.OpenPanel();
    }

    public void ExitToMainMenu()
    {
        if (!IsPaused || isTransitioning)
            return;

        if (controlsPanel.gameObject.activeSelf ||
            settingsPanel.gameObject.activeSelf)
            return;

        StartCoroutine(ExitAfterAnimation());
    }

    private IEnumerator ExitAfterAnimation()
    {
        isTransitioning = true;

        pausePanel.ClosePanel();

        yield return new WaitUntil(
            () => !pausePanel.gameObject.activeSelf
        );

        IsPaused = false;
        Time.timeScale = 1f;

        SceneManager.LoadScene(mainMenuScene);
    }

    private void OnDestroy()
    {
        if (IsPaused)
        {
            Time.timeScale = previousTimeScale;
            IsPaused = false;
        }
    }
}
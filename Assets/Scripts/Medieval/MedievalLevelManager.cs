
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class MedievalLevelManager : MonoBehaviour
{
    public enum LevelState
    {
        Playing,
        Victory,
        GameOver
    }

    [Header("Result Panels")]
    [SerializeField] private GameObject victoryPanel;
    [SerializeField] private GameObject gameOverPanel;

    [Header("Main References")]
    [SerializeField] private MonoBehaviour playerMovement;
    [SerializeField] private DarkSorcererAI boss;

    [Header("Gameplay Scripts")]
    [SerializeField] private MonoBehaviour[] gameplayScripts;

    [Header("Scene Settings")]
    [SerializeField] private string nextSceneName = "";

    [SerializeField] private string homeSceneName = "MainMenu";
    [SerializeField] private string egyptSceneName = "EgyptLevel";

    [Header("Popup Animation")]
    [SerializeField] private float popupDuration = 0.4f;
    [SerializeField] private float startScale = 0.7f;
    [SerializeField] private float overshootScale = 1.08f;

    [Header("Runtime")]
    [SerializeField] private LevelState currentState =
        LevelState.Playing;

    private bool gamePaused;
    private bool levelStarted;
    private bool introStarted;

    private Dictionary<MonoBehaviour, bool> originalStates =
        new Dictionary<MonoBehaviour, bool>();

    public LevelState CurrentState => currentState;
    public bool IsPlaying => currentState == LevelState.Playing;
    public bool LevelStarted => levelStarted;

    // =====================================
    // INITIALIZATION
    // =====================================

    private void Awake()
    {
        Time.timeScale = 1f;

        gamePaused = false;
        levelStarted = false;
        introStarted = false;

        currentState = LevelState.Playing;

        if (victoryPanel != null)
            victoryPanel.SetActive(false);

        if (gameOverPanel != null)
            gameOverPanel.SetActive(false);

        originalStates.Clear();

        if (gameplayScripts != null)
        {
            foreach (MonoBehaviour script in gameplayScripts)
            {
                if (script == null)
                    continue;

                if (!originalStates.ContainsKey(script))
                    originalStates.Add(script, script.enabled);

                script.enabled = false;
            }
        }

        if (playerMovement != null)
        {
            if (!originalStates.ContainsKey(playerMovement))
                originalStates.Add(
                    playerMovement,
                    playerMovement.enabled
                );

            playerMovement.enabled = false;
        }

        if (boss != null)
        {
            if (!originalStates.ContainsKey(boss))
                originalStates.Add(boss, boss.enabled);

            boss.enabled = false;
        }

        Debug.Log("MEDIEVAL LEVEL: Waiting for dialogue!");
    }

    // =====================================
    // BEGIN INTRO
    // =====================================

    public void BeginIntro()
    {
        if (introStarted || levelStarted)
            return;

        if (!IsPlaying)
            return;

        introStarted = true;

        Time.timeScale = 0f;

        Debug.Log("INTRO STARTED - GAME FROZEN!");
    }

    // =====================================
    // START LEVEL
    // =====================================

    public void StartLevel()
    {
        if (levelStarted || !IsPlaying)
            return;

        levelStarted = true;
        introStarted = false;

        Time.timeScale = 1f;
        gamePaused = false;

        foreach (KeyValuePair<MonoBehaviour, bool> entry
            in originalStates)
        {
            if (entry.Key != null)
                entry.Key.enabled = entry.Value;
        }

        if (playerMovement != null)
            playerMovement.enabled = true;

        if (boss != null)
            boss.enabled = true;

        Debug.Log("MEDIEVAL BATTLE STARTED!");
    }

    // =====================================
    // GAME OVER
    // =====================================

    public void GameOver()
    {
        if (!IsPlaying || !levelStarted)
            return;

        EndLevel(LevelState.GameOver);
    }

    // =====================================
    // VICTORY
    // =====================================

    public void Victory()
    {
        if (!IsPlaying || !levelStarted)
            return;

        EndLevel(LevelState.Victory);
    }

    // =====================================
    // END LEVEL
    // =====================================

    private void EndLevel(LevelState result)
    {
        if (!IsPlaying || !levelStarted)
            return;

        currentState = result;

        Time.timeScale = 0f;
        gamePaused = true;

        DisableGameplayScripts();

        GameObject panel = result == LevelState.Victory
            ? victoryPanel
            : gameOverPanel;

        if (panel != null)
        {
            panel.transform.SetAsLastSibling();
            StartCoroutine(ShowPopup(panel));
        }
        else
        {
            Debug.LogError(
                "MedievalLevelManager: Missing result panel!"
            );
        }

        Debug.Log("MEDIEVAL LEVEL RESULT: " + result);
    }

    private void DisableGameplayScripts()
    {
        foreach (KeyValuePair<MonoBehaviour, bool> entry
            in originalStates)
        {
            if (entry.Key != null)
                entry.Key.enabled = false;
        }
    }

    // =====================================
    // POPUP ANIMATION
    // =====================================

    private IEnumerator ShowPopup(GameObject panel)
    {
        RectTransform rect =
            panel.GetComponent<RectTransform>();

        CanvasGroup group =
            panel.GetComponent<CanvasGroup>();

        if (group == null)
            group = panel.AddComponent<CanvasGroup>();

        panel.SetActive(true);

        if (rect == null)
        {
            group.alpha = 1f;
            yield break;
        }

        Vector3 finalScale = Vector3.one;

        rect.localScale = finalScale * startScale;
        group.alpha = 0f;

        float elapsed = 0f;
        float firstPhase = 0.7f;

        while (elapsed < popupDuration)
        {
            elapsed += Time.unscaledDeltaTime;

            float progress = Mathf.Clamp01(
                elapsed / popupDuration
            );

            group.alpha = progress;

            float scale;

            if (progress < firstPhase)
            {
                float t = progress / firstPhase;

                scale = Mathf.Lerp(
                    startScale,
                    overshootScale,
                    Mathf.SmoothStep(0f, 1f, t)
                );
            }
            else
            {
                float t =
                    (progress - firstPhase) /
                    (1f - firstPhase);

                scale = Mathf.Lerp(
                    overshootScale,
                    1f,
                    Mathf.SmoothStep(0f, 1f, t)
                );
            }

            rect.localScale = finalScale * scale;

            yield return null;
        }

        rect.localScale = finalScale;
        group.alpha = 1f;
    }

    // =====================================
    // BUTTON 1 - HOME / MAIN MENU
    // =====================================

    public void GoToMainMenu()
    {
        LoadSceneByName(homeSceneName);
    }

    // =====================================
    // BUTTON 2 - EGYPT LEVEL
    // =====================================

    public void GoToEgyptLevel()
    {
        LoadSceneByName(egyptSceneName);
    }

    // =====================================
    // BUTTON 3 - RETRY CURRENT LEVEL
    // =====================================

    public void RetryLevel()
    {
        Time.timeScale = 1f;
        gamePaused = false;

        string currentScene =
            SceneManager.GetActiveScene().name;

        Debug.Log("RESTARTING LEVEL: " + currentScene);

        SceneManager.LoadScene(currentScene);
    }

    // =====================================
    // CONTINUE TO NEXT LEVEL
    // =====================================

    public void ContinueToNextLevel()
    {
        if (currentState != LevelState.Victory)
            return;

        LoadSceneByName(nextSceneName);
    }

    // =====================================
    // GENERAL SCENE LOADER
    // =====================================

    private void LoadSceneByName(string sceneName)
    {
        if (string.IsNullOrEmpty(sceneName))
        {
            Debug.LogError("SCENE NAME IS EMPTY!");
            return;
        }

        if (!Application.CanStreamedLevelBeLoaded(sceneName))
        {
            Debug.LogError(
                "SCENE NOT FOUND IN BUILD PROFILES: " +
                sceneName
            );

            return;
        }

        Time.timeScale = 1f;
        gamePaused = false;

        Debug.Log("LOADING SCENE: " + sceneName);

        SceneManager.LoadScene(sceneName);
    }

    // =====================================
    // TESTING
    // =====================================

    [ContextMenu("TEST - Victory")]
    private void TestVictory()
    {
        if (Application.isPlaying && levelStarted)
            Victory();
    }

    [ContextMenu("TEST - Game Over")]
    private void TestGameOver()
    {
        if (Application.isPlaying && levelStarted)
            GameOver();
    }

    // =====================================
    // CLEANUP
    // =====================================

    private void OnDestroy()
    {
        Time.timeScale = 1f;
    }
}


using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class VikingsLevelManager : MonoBehaviour
{
    public enum LevelState
    {
        Playing,
        Victory,
        VillageCaptured,
        GameOver,
        Intro
    }

    [Header("References")]
    [SerializeField] private CountdownTimer countdownTimer;
    [SerializeField] private EnemySpawner enemySpawner;

    [Header("Intro References")]
    [SerializeField] private MonoBehaviour playerMovement;

    [Header("Result Panels")]
    [SerializeField] private GameObject victoryPanel;
    [SerializeField] private GameObject villageCapturedPanel;
    [SerializeField] private GameObject gameOverPanel;

    [Header("Popup Animation")]
    [SerializeField] private float popupDuration = 0.4f;
    [SerializeField] private float startScale = 0.7f;
    [SerializeField] private float overshootScale = 1.08f;

    [Header("Level State")]
    [SerializeField] private LevelState currentState = LevelState.Intro;

    [Header("Scene Settings")]
    [SerializeField] private string nextSceneName = "MedievalLevel";

    private bool gamePaused;

    public LevelState CurrentState => currentState;

    public bool IsPlaying =>
        currentState == LevelState.Playing;

    // ---------- Initialization ----------

    private void Awake()
    {
        Time.timeScale = 1f;
        gamePaused = false;

        currentState = LevelState.Intro;

        if (victoryPanel != null)
            victoryPanel.SetActive(false);

        if (villageCapturedPanel != null)
            villageCapturedPanel.SetActive(false);

        if (gameOverPanel != null)
            gameOverPanel.SetActive(false);

        if (countdownTimer != null)
            countdownTimer.OnTimeExpired.AddListener(Victory);

        if (playerMovement != null)
            playerMovement.enabled = false;
    }

    
        private void Start()
        {
            // Start music immediately when the level loads.
            if (GameAudioManager.Instance != null)
            {
                GameAudioManager.Instance.PlayVikingsMusic();
            }

            // Keep gameplay disabled during intro.
            if (currentState == LevelState.Intro)
            {
                enemySpawner.StopSpawning();
                countdownTimer.StopCountdown();
            }
        }


    // ---------- Start Gameplay ----------

    public void StartGameplay()
    {
        if (currentState != LevelState.Intro)
            return;

        currentState = LevelState.Playing;


        if (playerMovement != null)
            playerMovement.enabled = true;

        if (countdownTimer != null)
            countdownTimer.StartCountdown();

        if (enemySpawner != null)
            enemySpawner.StartSpawning();

        Debug.Log("Viking Level: Gameplay Started!");
    }

    // ---------- Victory ----------

    public void Victory()
    {
        if (!IsPlaying)
            return;

        // Existing armor system
        VikingArmorProgress.GiveArmorToPlayer();

        Debug.Log(
            "Armor Owner: " +
            VikingArmorProgress.CurrentOwner
        );

        // Save result in GameProgressManager
        if (GameProgressManager.Instance != null)
        {
            GameProgressManager.Instance.MarkVillageDefended();
        }
        else
        {
            Debug.LogError(
                "GameProgressManager not found!"
            );
        }

        EndLevel(LevelState.Victory);
    }

    // ---------- Village Captured ----------

    public void VillageCaptured()
    {
        if (!IsPlaying)
            return;

        // Existing armor system
        VikingArmorProgress.GiveArmorToBoss();

        Debug.Log(
            "Armor Owner: " +
            VikingArmorProgress.CurrentOwner
        );

        // Save result in GameProgressManager
        if (GameProgressManager.Instance != null)
        {
            GameProgressManager.Instance.MarkVillageCaptured();
        }
        else
        {
            Debug.LogError(
                "GameProgressManager not found!"
            );
        }

        EndLevel(LevelState.VillageCaptured);
    }

    // ---------- Game Over ----------

    public void GameOver()
    {
        if (!IsPlaying)
            return;

        // No armor ownership changes on Game Over.
        // The village result is also left unchanged.

        EndLevel(LevelState.GameOver);
    }

    // ---------- End Level ----------

    private void EndLevel(LevelState newState)
    {
        if (!IsPlaying)
            return;

        currentState = newState;

        if (countdownTimer != null)
            countdownTimer.StopCountdown();

        if (enemySpawner != null)
            enemySpawner.StopSpawning();

        if (playerMovement != null)
            playerMovement.enabled = false;

        GameObject resultPanel = null;

        if (currentState == LevelState.Victory)
        {
            resultPanel = victoryPanel;
        }
        else if (currentState == LevelState.VillageCaptured)
        {
            resultPanel = villageCapturedPanel;
        }
        else if (currentState == LevelState.GameOver)
        {
            resultPanel = gameOverPanel;
        }

        if (resultPanel != null)
        {
            resultPanel.transform.SetAsLastSibling();
            StartCoroutine(ShowPopup(resultPanel));
        }

        if (GameAudioManager.Instance != null)
        {
            GameAudioManager.Instance.StopMusic();
        }

        Time.timeScale = 0f;
        gamePaused = true;

        Debug.Log("Level Result: " + currentState);
    }

    // ---------- Popup Animation ----------

    private IEnumerator ShowPopup(GameObject panel)
    {
        RectTransform rect =
            panel.GetComponent<RectTransform>();

        if (rect == null)
        {
            panel.SetActive(true);
            yield break;
        }

        CanvasGroup canvasGroup =
            panel.GetComponent<CanvasGroup>();

        if (canvasGroup == null)
            canvasGroup = panel.AddComponent<CanvasGroup>();

        panel.SetActive(true);

        Vector3 finalScale = Vector3.one;

        rect.localScale =
            finalScale * startScale;

        canvasGroup.alpha = 0f;

        float elapsed = 0f;
        float firstPhase = 0.7f;

        while (elapsed < popupDuration)
        {
            elapsed += Time.unscaledDeltaTime;

            float progress = Mathf.Clamp01(
                elapsed / popupDuration
            );

            canvasGroup.alpha = progress;

            if (progress < firstPhase)
            {
                float t = progress / firstPhase;

                float scale = Mathf.Lerp(
                    startScale,
                    overshootScale,
                    Mathf.SmoothStep(0f, 1f, t)
                );

                rect.localScale = finalScale * scale;
            }
            else
            {
                float t =
                    (progress - firstPhase) /
                    (1f - firstPhase);

                float scale = Mathf.Lerp(
                    overshootScale,
                    1f,
                    Mathf.SmoothStep(0f, 1f, t)
                );

                rect.localScale = finalScale * scale;
            }

            yield return null;
        }

        rect.localScale = finalScale;
        canvasGroup.alpha = 1f;

        Debug.Log("Result popup animation completed!");
    }

    // ---------- Testing ----------

    [ContextMenu("Test Village Captured")]
    private void TestVillageCaptured()
    {
        if (Application.isPlaying)
            VillageCaptured();
    }

    [ContextMenu("Test Game Over")]
    private void TestGameOver()
    {
        if (Application.isPlaying)
            GameOver();
    }

    // ---------- Cleanup ----------

    private void OnDestroy()
    {
        if (countdownTimer != null)
        {
            countdownTimer.OnTimeExpired.RemoveListener(Victory);
        }

        if (gamePaused)
            Time.timeScale = 1f;
    }

    // ---------- Scene Navigation ----------

    public void ContinueToNextLevel()
    {
        if (currentState != LevelState.Victory &&
            currentState != LevelState.VillageCaptured)
            return;

        Time.timeScale = 1f;
        gamePaused = false;

        SceneManager.LoadScene(nextSceneName);
    }

    public void RetryLevel()
    {
        Time.timeScale = 1f;
        gamePaused = false;

        SceneManager.LoadScene(
            SceneManager.GetActiveScene().name
        );
    }
}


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

    [Header("Level State")]
    [SerializeField] private LevelState currentState = LevelState.Intro;

    [Header("Scene Settings")]
    [SerializeField] private string nextSceneName = "MedievalLevel";

    private bool gamePaused;

    public LevelState CurrentState => currentState;

    public bool IsPlaying =>
        currentState == LevelState.Playing;

    private void Awake()
    {
        Time.timeScale = 1f;
        gamePaused = false;

        currentState = LevelState.Intro;

        victoryPanel.SetActive(false);
        villageCapturedPanel.SetActive(false);
        gameOverPanel.SetActive(false);

        countdownTimer.OnTimeExpired.AddListener(Victory);

        if (playerMovement != null)
            playerMovement.enabled = false;
    }

    private void Start()
    {
        if (currentState == LevelState.Intro)
        {
            enemySpawner.StopSpawning();
            countdownTimer.StopCountdown();
        }
    }

    public void StartGameplay()
    {
        if (currentState != LevelState.Intro)
            return;

        currentState = LevelState.Playing;

        if (playerMovement != null)
            playerMovement.enabled = true;

        countdownTimer.StartCountdown();
        enemySpawner.StartSpawning();

        Debug.Log("Viking Level: Gameplay Started!");
    }

    public void Victory()
    {
        if (!IsPlaying)
            return;

        VikingArmorProgress.GiveArmorToPlayer();

        Debug.Log("Armor Owner: " +
            VikingArmorProgress.CurrentOwner);

        EndLevel(LevelState.Victory);
    }

    public void VillageCaptured()
    {
        if (!IsPlaying)
            return;

        VikingArmorProgress.GiveArmorToBoss();

        Debug.Log("Armor Owner: " +
            VikingArmorProgress.CurrentOwner);

        EndLevel(LevelState.VillageCaptured);
    }

    public void GameOver()
    {
        if (!IsPlaying)
            return;

        EndLevel(LevelState.GameOver);
    }

    private void EndLevel(LevelState newState)
    {
        if (!IsPlaying)
            return;

        currentState = newState;

        countdownTimer.StopCountdown();
        enemySpawner.StopSpawning();

        if (playerMovement != null)
            playerMovement.enabled = false;

        if (currentState == LevelState.Victory)
        {
            victoryPanel.transform.SetAsLastSibling();
            victoryPanel.SetActive(true);
        }
        else if (currentState == LevelState.VillageCaptured)
        {
            villageCapturedPanel.transform.SetAsLastSibling();
            villageCapturedPanel.SetActive(true);
        }
        else if (currentState == LevelState.GameOver)
        {
            gameOverPanel.transform.SetAsLastSibling();
            gameOverPanel.SetActive(true);
        }

        Time.timeScale = 0f;
        gamePaused = true;

        Debug.Log("Level Result: " + currentState);
    }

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

    private void OnDestroy()
    {
        if (countdownTimer != null)
        {
            countdownTimer.OnTimeExpired.RemoveListener(Victory);
        }

        if (gamePaused)
            Time.timeScale = 1f;
    }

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

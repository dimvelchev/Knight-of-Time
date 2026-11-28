
using UnityEngine;

public enum EgyptArtifactChoice
{
    None,
    SunAmuletOfRa,
    EyeOfHorus
}

public class GameProgressManager : MonoBehaviour
{
    public static GameProgressManager Instance { get; private set; }

    public bool PharaohQuestCompleted { get; private set; }
    public EgyptArtifactChoice EgyptChoice { get; private set; }
    public bool SerumCollected { get; private set; }

    // New treasure progress
    public bool ElixirBottleBroken { get; private set; }
    public bool TreasurePuzzleCompleted { get; private set; }

    private const string QuestKey = "PharaohQuestCompleted";
    private const string ChoiceKey = "EgyptArtifactChoice";
    private const string SerumKey = "SerumCollected";
    private const string BottleBrokenKey = "ElixirBottleBroken";
    private const string PuzzleCompletedKey = "TreasurePuzzleCompleted";

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);

        LoadProgress();
    }

    public void MarkElixirBottleIntact()
    {
        ElixirBottleBroken = false;
        SerumCollected = true;

        SaveProgress();

        Debug.Log("Elixir collected successfully!");
    }
    public void MarkElixirBottleIntact()
    {
        ElixirBottleBroken = false;
        SerumCollected = true;

        SaveProgress();

        Debug.Log("Elixir collected successfully!");
    }
    public void MarkPharaohQuestCompleted()
    {
        PharaohQuestCompleted = true;
        SaveProgress();
    }

    public void ChooseRaPath()
    {
        EgyptChoice = EgyptArtifactChoice.SunAmuletOfRa;
        SaveProgress();
    }

    public void ChooseHorusPath()
    {
        EgyptChoice = EgyptArtifactChoice.EyeOfHorus;
        SaveProgress();
    }

    public void MarkSerumCollected()
    {
        SerumCollected = true;
        SaveProgress();

        Debug.Log("Serum collected!");
    }

    public void MarkElixirBottleBroken()
    {
        ElixirBottleBroken = true;
        SerumCollected = false;
        SaveProgress();

        Debug.Log("ELIXIR BOTTLE BROKEN!");
    }

    public void MarkTreasurePuzzleCompleted()
    {
        TreasurePuzzleCompleted = true;
        SaveProgress();

        Debug.Log("TREASURE PUZZLE COMPLETED!");
    }

    private void SaveProgress()
    {
        PlayerPrefs.SetInt(QuestKey, PharaohQuestCompleted ? 1 : 0);
        PlayerPrefs.SetInt(ChoiceKey, (int)EgyptChoice);
        PlayerPrefs.SetInt(SerumKey, SerumCollected ? 1 : 0);
        PlayerPrefs.SetInt(BottleBrokenKey, ElixirBottleBroken ? 1 : 0);
        PlayerPrefs.SetInt(PuzzleCompletedKey, TreasurePuzzleCompleted ? 1 : 0);

        PlayerPrefs.Save();
    }

    private void LoadProgress()
    {
        PharaohQuestCompleted = PlayerPrefs.GetInt(QuestKey, 0) == 1;

        EgyptChoice = (EgyptArtifactChoice)
            PlayerPrefs.GetInt(ChoiceKey, 0);

        SerumCollected = PlayerPrefs.GetInt(SerumKey, 0) == 1;

        ElixirBottleBroken =
            PlayerPrefs.GetInt(BottleBrokenKey, 0) == 1;

        TreasurePuzzleCompleted =
            PlayerPrefs.GetInt(PuzzleCompletedKey, 0) == 1;
    }

    public void ResetProgress()
    {
        PharaohQuestCompleted = false;
        EgyptChoice = EgyptArtifactChoice.None;
        SerumCollected = false;
        ElixirBottleBroken = false;
        TreasurePuzzleCompleted = false;

        SaveProgress();

        Debug.Log("Game progress reset!");
    }
}

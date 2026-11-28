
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

    private const string QuestKey = "PharaohQuestCompleted";
    private const string ChoiceKey = "EgyptArtifactChoice";
    private const string SerumKey = "SerumCollected";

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

    public void MarkPharaohQuestCompleted()
    {
        PharaohQuestCompleted = true;
        SaveProgress();

        Debug.Log("Pharaoh quest completed!");
    }

    public void ChooseRaPath()
    {
        EgyptChoice = EgyptArtifactChoice.SunAmuletOfRa;
        SaveProgress();

        Debug.Log("Selected path: Sun Amulet of Ra");
    }

    public void ChooseHorusPath()
    {
        EgyptChoice = EgyptArtifactChoice.EyeOfHorus;
        SaveProgress();

        Debug.Log("Selected path: Eye of Horus");
    }

    public void MarkSerumCollected()
    {
        SerumCollected = true;
        SaveProgress();

        Debug.Log("Serum of Eternal Life collected!");
    }

    private void SaveProgress()
    {
        PlayerPrefs.SetInt(QuestKey, PharaohQuestCompleted ? 1 : 0);
        PlayerPrefs.SetInt(ChoiceKey, (int)EgyptChoice);
        PlayerPrefs.SetInt(SerumKey, SerumCollected ? 1 : 0);

        PlayerPrefs.Save();
    }

    private void LoadProgress()
    {
        PharaohQuestCompleted =
            PlayerPrefs.GetInt(QuestKey, 0) == 1;

        EgyptChoice = (EgyptArtifactChoice)
            PlayerPrefs.GetInt(ChoiceKey, 0);

        SerumCollected =
            PlayerPrefs.GetInt(SerumKey, 0) == 1;
    }

    public void ResetProgress()
    {
        PharaohQuestCompleted = false;
        EgyptChoice = EgyptArtifactChoice.None;
        SerumCollected = false;

        SaveProgress();

        Debug.Log("Game progress reset!");
    }
}

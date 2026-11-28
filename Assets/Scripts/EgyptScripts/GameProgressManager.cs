
using UnityEngine;

public enum EgyptArtifactChoice
{
    None,
    SunAmuletOfRa,
    EyeOfHorus
}

public enum VillageResult
{
    NotPlayed,
    Defended,
    Captured
}

public enum VikingArmorOwner
{
    None,
    Player,
    Boss
}

public class GameProgressManager : MonoBehaviour
{
    public static GameProgressManager Instance { get; private set; }

    [Header("Egypt Progress")]
    public bool PharaohQuestCompleted { get; private set; }

    public EgyptArtifactChoice EgyptChoice { get; private set; }

    public bool SerumCollected { get; private set; }

    [Header("Vikings Progress")]
    public VillageResult CurrentVillageResult { get; private set; }

    public VikingArmorOwner CurrentArmorOwner { get; private set; }

    public bool VillageSaved =>
        CurrentVillageResult == VillageResult.Defended;

    public bool VillageCaptured =>
        CurrentVillageResult == VillageResult.Captured;

    public bool PlayerHasArmor =>
        CurrentArmorOwner == VikingArmorOwner.Player;

    public bool BossHasArmor =>
        CurrentArmorOwner == VikingArmorOwner.Boss;

    [Header("Artifact Checks")]
    public bool HasDamageBoost =>
        EgyptChoice == EgyptArtifactChoice.SunAmuletOfRa;

    public bool HasReviveArtifact =>
        EgyptChoice == EgyptArtifactChoice.EyeOfHorus;

    // SAVE KEYS

    private const string QuestKey = "PharaohQuestCompleted";
    private const string ChoiceKey = "EgyptArtifactChoice";
    private const string SerumKey = "SerumCollected";

    private const string VillageKey = "VikingsVillageResult";
    private const string ArmorKey = "VikingsArmorOwner";

    // ---------- INITIALIZATION ----------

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

    // ---------- EGYPT ----------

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

    // ---------- VIKINGS: VILLAGE RESULT ----------

    public void MarkVillageDefended()
    {
        CurrentVillageResult = VillageResult.Defended;
        CurrentArmorOwner = VikingArmorOwner.Player;

        SaveProgress();

        Debug.Log("Village defended! Armor belongs to Knight.");
    }

    public void MarkVillageCaptured()
    {
        CurrentVillageResult = VillageResult.Captured;
        CurrentArmorOwner = VikingArmorOwner.Boss;

        SaveProgress();

        Debug.Log("Village captured! Armor belongs to Boss.");
    }

    // ---------- ARMOR ----------

    public void GiveArmorToPlayer()
    {
        CurrentArmorOwner = VikingArmorOwner.Player;

        SaveProgress();

        Debug.Log("Armor given to Player!");
    }

    public void GiveArmorToBoss()
    {
        CurrentArmorOwner = VikingArmorOwner.Boss;

        SaveProgress();

        Debug.Log("Armor given to Boss!");
    }

    // ---------- SAVE / LOAD ----------

    private void SaveProgress()
    {
        PlayerPrefs.SetInt(
            QuestKey,
            PharaohQuestCompleted ? 1 : 0
        );

        PlayerPrefs.SetInt(
            ChoiceKey,
            (int)EgyptChoice
        );

        PlayerPrefs.SetInt(
            SerumKey,
            SerumCollected ? 1 : 0
        );

        PlayerPrefs.SetInt(
            VillageKey,
            (int)CurrentVillageResult
        );

        PlayerPrefs.SetInt(
            ArmorKey,
            (int)CurrentArmorOwner
        );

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

        CurrentVillageResult = (VillageResult)
            PlayerPrefs.GetInt(VillageKey, 0);

        CurrentArmorOwner = (VikingArmorOwner)
            PlayerPrefs.GetInt(ArmorKey, 0);
    }

    // ---------- RESET ----------

    public void ResetProgress()
    {
        PharaohQuestCompleted = false;
        EgyptChoice = EgyptArtifactChoice.None;
        SerumCollected = false;

        CurrentVillageResult = VillageResult.NotPlayed;
        CurrentArmorOwner = VikingArmorOwner.None;

        SaveProgress();

        Debug.Log("All game progress reset!");
    }
}

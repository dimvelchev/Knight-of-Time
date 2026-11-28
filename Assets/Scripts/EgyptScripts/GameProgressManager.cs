
using UnityEngine;

// ==========================================
// EGYPT ENUMS
// ==========================================

public enum EgyptArtifactChoice
{
    None,
    SunAmuletOfRa,
    EyeOfHorus
}

public enum EgyptDoorChoice
{
    None,
    TopDoor,
    BottomDoor
}

// ==========================================
// VIKINGS ENUMS
// ==========================================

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

// ==========================================
// GAME PROGRESS MANAGER
// ==========================================

public class GameProgressManager : MonoBehaviour
{
    public static GameProgressManager Instance { get; private set; }

    // ======================================
    // EGYPT PROGRESS
    // ======================================

    [Header("Egypt Progress")]

    public bool PharaohQuestCompleted { get; private set; }

    public EgyptArtifactChoice EgyptChoice { get; private set; }

    public EgyptDoorChoice SelectedEgyptDoor { get; private set; }

    public bool SerumCollected { get; private set; }

    public bool ElixirBottleBroken { get; private set; }

    public bool TreasurePuzzleCompleted { get; private set; }


    // ======================================
    // VIKINGS PROGRESS
    // ======================================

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


    // ======================================
    // ARTIFACT CHECKS
    // ======================================

    [Header("Artifact Checks")]

    public bool HasDamageBoost =>
        EgyptChoice == EgyptArtifactChoice.SunAmuletOfRa;

    public bool HasReviveArtifact =>
        EgyptChoice == EgyptArtifactChoice.EyeOfHorus;


    // ======================================
    // SAVE KEYS
    // ======================================

    private const string QuestKey = "PharaohQuestCompleted";
    private const string ChoiceKey = "EgyptArtifactChoice";
    private const string SerumKey = "SerumCollected";

    private const string EgyptDoorKey = "EgyptDoorChoice";
    private const string ElixirBrokenKey = "EgyptElixirBroken";
    private const string TreasurePuzzleKey = "EgyptTreasurePuzzleCompleted";

    private const string VillageKey = "VikingsVillageResult";
    private const string ArmorKey = "VikingsArmorOwner";


    // ======================================
    // INITIALIZATION
    // ======================================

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


    // ======================================
    // EGYPT - PHARAOH QUEST
    // ======================================

    public void MarkPharaohQuestCompleted()
    {
        PharaohQuestCompleted = true;

        SaveProgress();

        Debug.Log("Pharaoh quest completed!");
    }


    // ======================================
    // EGYPT - ARTIFACT CHOICE
    // ======================================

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


    // ======================================
    // EGYPT - DOOR CHOICE
    // ======================================

    public void ChooseTopEgyptDoor()
    {
        SelectedEgyptDoor = EgyptDoorChoice.TopDoor;

        SaveProgress();

        Debug.Log("Egypt: Top door selected!");
    }

    public void ChooseBottomEgyptDoor()
    {
        SelectedEgyptDoor = EgyptDoorChoice.BottomDoor;

        SaveProgress();

        Debug.Log("Egypt: Bottom door selected!");
    }


    // ======================================
    // EGYPT - SERUM / ELIXIR
    // ======================================

    public void MarkSerumCollected()
    {
        SerumCollected = true;
        ElixirBottleBroken = false;

        SaveProgress();

        Debug.Log("Serum of Eternal Life collected!");
    }

    public void MarkElixirBottleBroken()
    {
        ElixirBottleBroken = true;
        SerumCollected = false;

        SaveProgress();

        Debug.Log("Egypt: Elixir bottle broken!");
    }

    public void MarkElixirBottleIntact()
    {
        ElixirBottleBroken = false;

        SaveProgress();

        Debug.Log("Egypt: Elixir bottle is intact!");
    }


    // ======================================
    // EGYPT - TREASURE PUZZLE
    // ======================================

    public void MarkTreasurePuzzleCompleted()
    {
        TreasurePuzzleCompleted = true;

        SaveProgress();

        Debug.Log("Egypt: Treasure puzzle completed!");
    }

    public void MarkTreasurePuzzleFailed()
    {
        TreasurePuzzleCompleted = false;

        SaveProgress();

        Debug.Log("Egypt: Treasure puzzle failed!");
    }


    // ======================================
    // VIKINGS - VILLAGE RESULT
    // ======================================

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


    // ======================================
    // VIKINGS - ARMOR
    // ======================================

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


    // ======================================
    // SAVE PROGRESS
    // ======================================

    private void SaveProgress()
    {
        // EGYPT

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
            EgyptDoorKey,
            (int)SelectedEgyptDoor
        );

        PlayerPrefs.SetInt(
            ElixirBrokenKey,
            ElixirBottleBroken ? 1 : 0
        );

        PlayerPrefs.SetInt(
            TreasurePuzzleKey,
            TreasurePuzzleCompleted ? 1 : 0
        );


        // VIKINGS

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


    // ======================================
    // LOAD PROGRESS
    // ======================================

    private void LoadProgress()
    {
        // EGYPT

        PharaohQuestCompleted =
            PlayerPrefs.GetInt(QuestKey, 0) == 1;

        EgyptChoice = (EgyptArtifactChoice)
            PlayerPrefs.GetInt(ChoiceKey, 0);

        SerumCollected =
            PlayerPrefs.GetInt(SerumKey, 0) == 1;

        SelectedEgyptDoor = (EgyptDoorChoice)
            PlayerPrefs.GetInt(EgyptDoorKey, 0);

        ElixirBottleBroken =
            PlayerPrefs.GetInt(ElixirBrokenKey, 0) == 1;

        TreasurePuzzleCompleted =
            PlayerPrefs.GetInt(TreasurePuzzleKey, 0) == 1;


        // VIKINGS

        CurrentVillageResult = (VillageResult)
            PlayerPrefs.GetInt(VillageKey, 0);

        CurrentArmorOwner = (VikingArmorOwner)
            PlayerPrefs.GetInt(ArmorKey, 0);

        Debug.Log("Game progress loaded!");
    }


    // ======================================
    // RESET ALL PROGRESS
    // ======================================

    public void ResetProgress()
    {
        // EGYPT

        PharaohQuestCompleted = false;

        EgyptChoice = EgyptArtifactChoice.None;

        SelectedEgyptDoor = EgyptDoorChoice.None;

        SerumCollected = false;

        ElixirBottleBroken = false;

        TreasurePuzzleCompleted = false;


        // VIKINGS

        CurrentVillageResult = VillageResult.NotPlayed;

        CurrentArmorOwner = VikingArmorOwner.None;


        SaveProgress();

        Debug.Log("All game progress reset!");
    }
}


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

[DisallowMultipleComponent]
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

    public bool TreasurePuzzleFailed { get; private set; }

    public bool TreasurePuzzleCompleted { get; private set; }

    public bool EgyptLevelCompleted { get; private set; }

    // ======================================
    // PHARAOH CURSE
    // ======================================

    [Header("Pharaoh Curse")]

    public bool FirstPuzzleAttemptRecorded { get; private set; }

    public bool FirstPuzzleAttemptSolved { get; private set; }

    public bool PharaohCurse { get; private set; }

    public bool PharaohCurseActivated { get; private set; }

    public bool PharaohCurseActive => PharaohCurse;

    public bool HasPharaohCurse => PharaohCurse;

    // ======================================
    // VIKINGS PROGRESS
    // ======================================

    [Header("Vikings Progress")]

    public VillageResult CurrentVillageResult { get; private set; }

    public VikingArmorOwner CurrentArmorOwner { get; private set; }

    public bool SecondLevelCompleted { get; private set; }

    public bool SecondLevelWon { get; private set; }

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

    public bool HasVikingArmor =>
        PlayerHasArmor;

    // ======================================
    // SAVE KEYS
    // ======================================

    private const string QuestKey = "PharaohQuestCompleted";

    private const string ChoiceKey = "EgyptArtifactChoice";

    private const string EgyptDoorChoiceKey = "Egypt_SelectedDoor";

    private const string SerumKey = "SerumCollected";

    private const string ElixirBottleBrokenKey =
        "Egypt_ElixirBottleBroken";

    private const string TreasurePuzzleFailedKey =
        "Egypt_TreasurePuzzleFailed";

    private const string TreasurePuzzleCompletedKey =
        "Egypt_TreasurePuzzleCompleted";

    private const string EgyptCompletedKey =
        "EgyptLevelCompleted";

    private const string PuzzleRecordedKey =
        "FirstPuzzleAttemptRecorded";

    private const string PuzzleSolvedKey =
        "FirstPuzzleAttemptSolved";

    private const string CurseKey =
        "PharaohCurse";

    private const string CurseActivatedKey =
        "PharaohCurseActivated";

    private const string VillageKey =
        "VikingsVillageResult";

    private const string ArmorKey =
        "VikingsArmorOwner";

    private const string SecondCompletedKey =
        "SecondLevelCompleted";

    private const string SecondWonKey =
        "SecondLevelWon";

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

        Debug.Log("BUTTERFLY EFFECT SYSTEM READY!");
    }

    private void OnDestroy()
    {
        if (Instance == this)
            Instance = null;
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

        EgyptChoice = EgyptArtifactChoice.EyeOfHorus;

        SaveProgress();

        Debug.Log("TOP DOOR SELECTED - EYE OF HORUS!");
    }

    public void ChooseBottomEgyptDoor()
    {
        SelectedEgyptDoor = EgyptDoorChoice.BottomDoor;

        EgyptChoice = EgyptArtifactChoice.SunAmuletOfRa;

        SaveProgress();

        Debug.Log("BOTTOM DOOR SELECTED - SUN AMULET OF RA!");
    }

    // ======================================
    // EGYPT - SERUM / ELIXIR
    // ======================================

    public void MarkSerumCollected()
    {
        SerumCollected = true;

        SaveProgress();

        Debug.Log("Serum of Eternal Life collected!");
    }

    public void MarkElixirBottleBroken()
    {
        ElixirBottleBroken = true;

        SerumCollected = false;

        SaveProgress();

        Debug.Log("ELIXIR BOTTLE BROKEN!");
    }

    // ======================================
    // EGYPT - TREASURE PUZZLE FAILURE
    // ======================================

    public void MarkTreasurePuzzleFailed()
    {
        TreasurePuzzleFailed = true;

        TreasurePuzzleCompleted = false;

        ElixirBottleBroken = true;

        SerumCollected = false;

        // Record the first failed attempt.
        if (!FirstPuzzleAttemptRecorded)
        {
            FirstPuzzleAttemptRecorded = true;

            FirstPuzzleAttemptSolved = false;
        }

        // Failed first attempt gives Pharaoh Curse.
        if (!FirstPuzzleAttemptSolved)
        {
            PharaohCurse = true;

            Debug.Log("PHARAOH CURSE RECEIVED!");
        }

        SaveProgress();

        Debug.Log("================================");
        Debug.Log("TREASURE PUZZLE FAILED!");
        Debug.Log("FIRST ATTEMPT RECORDED: " +
            FirstPuzzleAttemptRecorded);
        Debug.Log("FIRST ATTEMPT SOLVED: " +
            FirstPuzzleAttemptSolved);
        Debug.Log("PHARAOH CURSE: " + PharaohCurse);
        Debug.Log("================================");
    }

    // ======================================
    // EGYPT - TREASURE PUZZLE SUCCESS
    // ======================================

    public void MarkTreasurePuzzleCompleted()
    {
        TreasurePuzzleCompleted = true;

        TreasurePuzzleFailed = false;

        ElixirBottleBroken = false;

        SerumCollected = true;

        // Only the first attempt is recorded.
        if (!FirstPuzzleAttemptRecorded)
        {
            RegisterFirstPuzzleAttempt(true);
        }

        SaveProgress();

        Debug.Log("TREASURE PUZZLE COMPLETED!");
    }

    // ======================================
    // EGYPT - LEVEL COMPLETED
    // ======================================

    public void MarkEgyptLevelCompleted()
    {
        EgyptLevelCompleted = true;

        SaveProgress();

        Debug.Log("EGYPT LEVEL COMPLETED!");
    }

    // ======================================
    // FIRST PUZZLE ATTEMPT
    // ======================================

    public void RegisterFirstPuzzleAttempt(bool solved)
    {
        if (FirstPuzzleAttemptRecorded)
        {
            Debug.Log("First puzzle attempt already recorded!");
            return;
        }

        FirstPuzzleAttemptRecorded = true;

        FirstPuzzleAttemptSolved = solved;

        if (!solved)
        {
            PharaohCurse = true;

            Debug.Log("PHARAOH CURSE RECEIVED!");
        }
        else
        {
            PharaohCurse = false;

            Debug.Log("Puzzle solved on first attempt!");
        }

        SaveProgress();
    }

    // ======================================
    // PHARAOH CURSE - LEVEL 3
    // ======================================

    public bool ActivatePharaohCurse()
    {
        if (!PharaohCurse)
        {
            Debug.Log("Player does not have Pharaoh Curse!");
            return false;
        }

        if (PharaohCurseActivated)
        {
            Debug.Log("Pharaoh Curse already activated!");
            return false;
        }

        PharaohCurseActivated = true;

        SaveProgress();

        Debug.Log("PHARAOH CURSE ACTIVATED IN LEVEL 3!");

        return true;
    }

    // ======================================
    // VIKINGS - VILLAGE RESULT
    // ======================================

    public void MarkVillageDefended()
    {
        CurrentVillageResult = VillageResult.Defended;

        CurrentArmorOwner = VikingArmorOwner.Player;

        SecondLevelCompleted = true;

        SecondLevelWon = true;

        SaveProgress();

        Debug.Log("Village defended! Armor belongs to Knight.");
    }

    public void MarkVillageCaptured()
    {
        CurrentVillageResult = VillageResult.Captured;

        CurrentArmorOwner = VikingArmorOwner.Boss;

        SecondLevelCompleted = true;

        SecondLevelWon = false;

        SaveProgress();

        Debug.Log("Village captured! Armor belongs to Boss.");
    }

    // ======================================
    // SECOND LEVEL RESULT
    // ======================================

    public void RecordSecondLevelResult(
        bool won,
        bool armorReceived)
    {
        SecondLevelCompleted = true;

        SecondLevelWon = won;

        if (won && armorReceived)
        {
            CurrentArmorOwner = VikingArmorOwner.Player;
        }
        else if (!won && armorReceived)
        {
            CurrentArmorOwner = VikingArmorOwner.Boss;
        }
        else
        {
            CurrentArmorOwner = VikingArmorOwner.None;
        }

        CurrentVillageResult = won
            ? VillageResult.Defended
            : VillageResult.Captured;

        SaveProgress();

        Debug.Log(
            "Second Level Completed: " + SecondLevelCompleted +
            " | Won: " + SecondLevelWon +
            " | Armor Owner: " + CurrentArmorOwner
        );
    }

    // ======================================
    // ARMOR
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
            EgyptDoorChoiceKey,
            (int)SelectedEgyptDoor
        );

        PlayerPrefs.SetInt(
            SerumKey,
            SerumCollected ? 1 : 0
        );

        PlayerPrefs.SetInt(
            ElixirBottleBrokenKey,
            ElixirBottleBroken ? 1 : 0
        );

        PlayerPrefs.SetInt(
            TreasurePuzzleFailedKey,
            TreasurePuzzleFailed ? 1 : 0
        );

        PlayerPrefs.SetInt(
            TreasurePuzzleCompletedKey,
            TreasurePuzzleCompleted ? 1 : 0
        );

        PlayerPrefs.SetInt(
            EgyptCompletedKey,
            EgyptLevelCompleted ? 1 : 0
        );

        // Compatibility with previous scripts.

        PlayerPrefs.SetInt(
            "Egypt_SerumCollected",
            SerumCollected ? 1 : 0
        );

        // PHARAOH CURSE

        PlayerPrefs.SetInt(
            PuzzleRecordedKey,
            FirstPuzzleAttemptRecorded ? 1 : 0
        );

        PlayerPrefs.SetInt(
            PuzzleSolvedKey,
            FirstPuzzleAttemptSolved ? 1 : 0
        );

        PlayerPrefs.SetInt(
            CurseKey,
            PharaohCurse ? 1 : 0
        );

        PlayerPrefs.SetInt(
            "PharaohCurseActive",
            PharaohCurse ? 1 : 0
        );

        PlayerPrefs.SetInt(
            CurseActivatedKey,
            PharaohCurseActivated ? 1 : 0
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

        PlayerPrefs.SetInt(
            SecondCompletedKey,
            SecondLevelCompleted ? 1 : 0
        );

        PlayerPrefs.SetInt(
            SecondWonKey,
            SecondLevelWon ? 1 : 0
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

        SelectedEgyptDoor = (EgyptDoorChoice)
            PlayerPrefs.GetInt(EgyptDoorChoiceKey, 0);

        SerumCollected =
            PlayerPrefs.GetInt(
                "Egypt_SerumCollected",
                PlayerPrefs.GetInt(SerumKey, 0)
            ) == 1;

        ElixirBottleBroken =
            PlayerPrefs.GetInt(ElixirBottleBrokenKey, 0) == 1;

        TreasurePuzzleFailed =
            PlayerPrefs.GetInt(TreasurePuzzleFailedKey, 0) == 1;

        TreasurePuzzleCompleted =
            PlayerPrefs.GetInt(TreasurePuzzleCompletedKey, 0) == 1;

        EgyptLevelCompleted =
            PlayerPrefs.GetInt(EgyptCompletedKey, 0) == 1;

        // PHARAOH CURSE

        FirstPuzzleAttemptRecorded =
            PlayerPrefs.GetInt(PuzzleRecordedKey, 0) == 1;

        FirstPuzzleAttemptSolved =
            PlayerPrefs.GetInt(PuzzleSolvedKey, 0) == 1;

        PharaohCurse =
            PlayerPrefs.GetInt(
                CurseKey,
                PlayerPrefs.GetInt("PharaohCurseActive", 0)
            ) == 1;

        PharaohCurseActivated =
            PlayerPrefs.GetInt(CurseActivatedKey, 0) == 1;

        // VIKINGS

        CurrentVillageResult = (VillageResult)
            PlayerPrefs.GetInt(VillageKey, 0);

        CurrentArmorOwner = (VikingArmorOwner)
            PlayerPrefs.GetInt(ArmorKey, 0);

        SecondLevelCompleted =
            PlayerPrefs.GetInt(SecondCompletedKey, 0) == 1;

        SecondLevelWon =
            PlayerPrefs.GetInt(SecondWonKey, 0) == 1;

        Debug.Log("BUTTERFLY EFFECT DATA LOADED!");

        Debug.Log("PHARAOH CURSE LOADED: " + PharaohCurse);

        Debug.Log(
            "PHARAOH CURSE ALREADY ACTIVATED: " +
            PharaohCurseActivated
        );

        Debug.Log(
            "FIRST PUZZLE ATTEMPT SOLVED: " +
            FirstPuzzleAttemptSolved
        );
    }

    // ======================================
    // RESET ALL PROGRESS
    // ======================================

    [ContextMenu("RESET ALL GAME PROGRESS")]
    public void ResetProgress()
    {
        // EGYPT

        PharaohQuestCompleted = false;

        EgyptChoice = EgyptArtifactChoice.None;

        SelectedEgyptDoor = EgyptDoorChoice.None;

        SerumCollected = false;

        ElixirBottleBroken = false;

        TreasurePuzzleFailed = false;

        TreasurePuzzleCompleted = false;

        EgyptLevelCompleted = false;

        // PHARAOH CURSE

        FirstPuzzleAttemptRecorded = false;

        FirstPuzzleAttemptSolved = false;

        PharaohCurse = false;

        PharaohCurseActivated = false;

        // VIKINGS

        CurrentVillageResult = VillageResult.NotPlayed;

        CurrentArmorOwner = VikingArmorOwner.None;

        SecondLevelCompleted = false;

        SecondLevelWon = false;

        SaveProgress();

        Debug.Log("ALL GAME PROGRESS RESET!");
    }
}

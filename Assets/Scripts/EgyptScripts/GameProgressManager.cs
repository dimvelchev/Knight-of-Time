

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

    public bool EgyptLevelCompleted { get; private set; }

    [Header("Pharaoh Curse")]
    public bool FirstPuzzleAttemptRecorded { get; private set; }

    public bool FirstPuzzleAttemptSolved { get; private set; }

    public bool PharaohCurse { get; private set; }

    public bool PharaohCurseActivated { get; private set; }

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

    [Header("Artifact Checks")]
    public bool HasDamageBoost =>
        EgyptChoice == EgyptArtifactChoice.SunAmuletOfRa;

    public bool HasReviveArtifact =>
        EgyptChoice == EgyptArtifactChoice.EyeOfHorus;

    public bool HasPharaohCurse =>
        PharaohCurse;

    public bool HasVikingArmor =>
        PlayerHasArmor;

    // SAVE KEYS

    private const string QuestKey = "PharaohQuestCompleted";
    private const string ChoiceKey = "EgyptArtifactChoice";
    private const string SerumKey = "SerumCollected";

    private const string VillageKey = "VikingsVillageResult";
    private const string ArmorKey = "VikingsArmorOwner";

    private const string EgyptCompletedKey = "EgyptLevelCompleted";

    private const string PuzzleRecordedKey = "FirstPuzzleAttemptRecorded";
    private const string PuzzleSolvedKey = "FirstPuzzleAttemptSolved";
    private const string CurseKey = "PharaohCurse";
    private const string CurseActivatedKey = "PharaohCurseActivated";

    private const string SecondCompletedKey = "SecondLevelCompleted";
    private const string SecondWonKey = "SecondLevelWon";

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

        Debug.Log("BUTTERFLY EFFECT SYSTEM READY!");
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

    public void MarkEgyptLevelCompleted()
    {
        EgyptLevelCompleted = true;

        SaveProgress();

        Debug.Log("Egypt level completed!");
    }

    // ---------- FIRST PUZZLE ATTEMPT ----------

    public void RegisterFirstPuzzleAttempt(bool solved)
    {
        // Record only the FIRST attempt.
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

    // ---------- PHARAOH CURSE - LEVEL 3 ----------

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

    // ---------- VIKINGS: VILLAGE RESULT ----------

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

    // ---------- SECOND LEVEL RESULT ----------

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
        // Egypt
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
            EgyptCompletedKey,
            EgyptLevelCompleted ? 1 : 0
        );

        // Puzzle and Curse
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
            CurseActivatedKey,
            PharaohCurseActivated ? 1 : 0
        );

        // Vikings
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

    private void LoadProgress()
    {
        // Egypt
        PharaohQuestCompleted =
            PlayerPrefs.GetInt(QuestKey, 0) == 1;

        EgyptChoice = (EgyptArtifactChoice)
            PlayerPrefs.GetInt(ChoiceKey, 0);

        SerumCollected =
            PlayerPrefs.GetInt(SerumKey, 0) == 1;

        EgyptLevelCompleted =
            PlayerPrefs.GetInt(EgyptCompletedKey, 0) == 1;

        // Puzzle and Curse
        FirstPuzzleAttemptRecorded =
            PlayerPrefs.GetInt(PuzzleRecordedKey, 0) == 1;

        FirstPuzzleAttemptSolved =
            PlayerPrefs.GetInt(PuzzleSolvedKey, 0) == 1;

        PharaohCurse =
            PlayerPrefs.GetInt(CurseKey, 0) == 1;

        PharaohCurseActivated =
            PlayerPrefs.GetInt(CurseActivatedKey, 0) == 1;

        // Vikings
        CurrentVillageResult = (VillageResult)
            PlayerPrefs.GetInt(VillageKey, 0);

        CurrentArmorOwner = (VikingArmorOwner)
            PlayerPrefs.GetInt(ArmorKey, 0);

        SecondLevelCompleted =
            PlayerPrefs.GetInt(SecondCompletedKey, 0) == 1;

        SecondLevelWon =
            PlayerPrefs.GetInt(SecondWonKey, 0) == 1;

        Debug.Log("BUTTERFLY EFFECT DATA LOADED!");
    }

    // ---------- RESET ----------

    public void ResetProgress()
    {
        PharaohQuestCompleted = false;
        EgyptChoice = EgyptArtifactChoice.None;
        SerumCollected = false;
        EgyptLevelCompleted = false;

        FirstPuzzleAttemptRecorded = false;
        FirstPuzzleAttemptSolved = false;
        PharaohCurse = false;
        PharaohCurseActivated = false;

        CurrentVillageResult = VillageResult.NotPlayed;
        CurrentArmorOwner = VikingArmorOwner.None;

        SecondLevelCompleted = false;
        SecondLevelWon = false;

        SaveProgress();

        Debug.Log("ALL GAME PROGRESS RESET!");
    }
}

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

    // ======================================
    // VIKINGS PROGRESS
    // ======================================

    [Header("Vikings Progress")]
    public VillageResult CurrentVillageResult { get; private set; }
    public VikingArmorOwner CurrentArmorOwner { get; private set; }
    public bool SecondLevelCompleted { get; private set; }
    public bool SecondLevelWon { get; private set; }

    public bool VillageSaved => CurrentVillageResult == VillageResult.Defended;
    public bool VillageCaptured => CurrentVillageResult == VillageResult.Captured;
    public bool PlayerHasArmor => CurrentArmorOwner == VikingArmorOwner.Player;
    public bool BossHasArmor => CurrentArmorOwner == VikingArmorOwner.Boss;

    // ======================================
    // ARTIFACT / PROGRESS CHECKS
    // ======================================

    [Header("Artifact Checks")]
    public bool HasDamageBoost => EgyptChoice == EgyptArtifactChoice.SunAmuletOfRa;
    public bool HasReviveArtifact => EgyptChoice == EgyptArtifactChoice.EyeOfHorus;
    public bool HasPharaohCurse => PharaohCurse;
    public bool HasVikingArmor => PlayerHasArmor;

    // ======================================
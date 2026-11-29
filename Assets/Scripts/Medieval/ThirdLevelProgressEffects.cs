
using System.Collections;
using UnityEngine;

public class ThirdLevelProgressEffects : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private KnightHealth knightHealth;
    [SerializeField] private DarkSorcererAI boss;
    [SerializeField] private MedievalLevelManager levelManager;

    [Header("Viking Armor Bonus")]
    [SerializeField] private int armorHealthBonus = 50;

    [Header("Runtime")]
    [SerializeField] private bool effectsApplied;

    // =====================================
    // INITIALIZATION
    // =====================================

    private void Start()
    {
        if (knightHealth == null)
            knightHealth = FindFirstObjectByType<KnightHealth>();

        if (boss == null)
            boss = FindFirstObjectByType<DarkSorcererAI>();

        if (levelManager == null)
            levelManager =
                FindFirstObjectByType<MedievalLevelManager>();

        if (levelManager == null)
        {
            Debug.LogError(
                "ThirdLevelProgressEffects: Level Manager missing!"
            );

            return;
        }

        StartCoroutine(WaitForBattleStart());
    }

    // =====================================
    // WAIT FOR FAIRY DIALOGUE AND CURSE
    // =====================================

    private IEnumerator WaitForBattleStart()
    {
        Debug.Log(
            "WAITING FOR FAIRY DIALOGUE AND PHARAOH CURSE..."
        );

        while (!levelManager.LevelStarted &&
               levelManager.IsPlaying)
        {
            yield return null;
        }

        if (!levelManager.LevelStarted)
            yield break;

        ApplyProgressEffects();
    }

    // =====================================
    // APPLY PROGRESS EFFECTS
    // =====================================

    public void ApplyProgressEffects()
    {
        if (effectsApplied)
            return;

        GameProgressManager progress =
            GameProgressManager.Instance;

        if (progress == null)
        {
            Debug.LogError(
                "GameProgressManager is missing!"
            );

            return;
        }

        effectsApplied = true;

        Debug.Log("================================");
        Debug.Log("THIRD LEVEL BUTTERFLY EFFECTS");
        Debug.Log("================================");

        // Viking armor
        ApplyVikingArmor(progress);

        // Egyptian artifact information
        ApplyEgyptArtifact(progress);

        // Pharaoh Curse is handled by MedievalIntroDialogue.
        Debug.Log(
            "PHARAOH CURSE HANDLED BY INTRO DIALOGUE."
        );

        Debug.Log("ALL PROGRESS EFFECTS APPLIED!");
    }

    // =====================================
    // VIKING ARMOR
    // =====================================

    private void ApplyVikingArmor(GameProgressManager progress)
    {
        if (!progress.SecondLevelCompleted)
        {
            Debug.Log(
                "Viking level has not been completed."
            );

            return;
        }

        // PLAYER OWNS ARMOR

        if (progress.PlayerHasArmor)
        {
            if (knightHealth == null)
            {
                Debug.LogError(
                    "KnightHealth is missing!"
                );

                return;
            }

            knightHealth.IncreaseMaxHealth(
                armorHealthBonus,
                true
            );

            Debug.Log(
                "VIKING ARMOR: KNIGHT RECEIVES +" +
                armorHealthBonus + " HP!"
            );
        }

        // BOSS OWNS ARMOR

        else if (progress.BossHasArmor)
        {
            if (boss == null)
            {
                Debug.LogError(
                    "DarkSorcererAI is missing!"
                );

                return;
            }

            boss.IncreaseMaxHealth(armorHealthBonus);

            Debug.Log(
                "VIKING ARMOR: BOSS RECEIVES +" +
                armorHealthBonus + " HP!"
            );
        }
        else
        {
            Debug.Log(
                "No Viking armor awarded."
            );
        }
    }

    // =====================================
    // EGYPT ARTIFACT
    // =====================================

    private void ApplyEgyptArtifact(GameProgressManager progress)
    {
        switch (progress.EgyptChoice)
        {
            case EgyptArtifactChoice.SunAmuletOfRa:

                Debug.Log(
                    "SUN AMULET OF RA SELECTED!"
                );

                break;

            case EgyptArtifactChoice.EyeOfHorus:

                Debug.Log(
                    "EYE OF HORUS SELECTED!"
                );

                break;

            default:

                Debug.Log(
                    "No Egyptian artifact selected."
                );

                break;
        }
    }
}

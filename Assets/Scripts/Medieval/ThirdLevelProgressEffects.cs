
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

    [Header("Pharaoh Curse")]
    [SerializeField] private int curseDamage = 30;

    [Header("Runtime")]
    [SerializeField] private bool effectsApplied;

    private void Start()
    {
        // Find missing references automatically.

        if (knightHealth == null)
            knightHealth = FindFirstObjectByType<KnightHealth>();

        if (boss == null)
            boss = FindFirstObjectByType<DarkSorcererAI>();

        if (levelManager == null)
            levelManager = FindFirstObjectByType<MedievalLevelManager>();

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
    // WAIT FOR FAIRY DIALOGUE
    // =====================================

    private IEnumerator WaitForBattleStart()
    {
        Debug.Log("WAITING FOR FAIRY DIALOGUE TO FINISH...");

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
    // APPLY ALL PROGRESS EFFECTS
    // =====================================

    public void ApplyProgressEffects()
    {
        if (effectsApplied)
            return;

        effectsApplied = true;

        GameProgressManager progress =
            GameProgressManager.Instance;

        if (progress == null)
        {
            Debug.LogError(
                "GameProgressManager is missing!"
            );

            return;
        }

        Debug.Log("================================");
        Debug.Log("THIRD LEVEL BUTTERFLY EFFECTS");
        Debug.Log("================================");

        ApplyVikingArmor(progress);

        ApplyPharaohCurse(progress);

        ApplyEgyptArtifact(progress);

        Debug.Log("ALL PROGRESS EFFECTS APPLIED!");
    }

    // =====================================
    // VIKING ARMOR
    // =====================================

    private void ApplyVikingArmor(GameProgressManager progress)
    {
        if (!progress.SecondLevelCompleted)
        {
            Debug.Log("Viking level has not been completed.");
            return;
        }

        // PLAYER OWNS ARMOR

        if (progress.PlayerHasArmor)
        {
            if (knightHealth == null)
            {
                Debug.LogError("KnightHealth is missing!");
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
                Debug.LogError("DarkSorcererAI is missing!");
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
            Debug.Log("No Viking armor awarded.");
        }
    }

    // =====================================
    // PHARAOH CURSE
    // =====================================

    private void ApplyPharaohCurse(GameProgressManager progress)
    {
        if (!progress.HasPharaohCurse)
        {
            Debug.Log("NO PHARAOH CURSE!");
            return;
        }

        if (knightHealth == null)
        {
            Debug.LogError(
                "Cannot apply Pharaoh Curse: KnightHealth missing!"
            );

            return;
        }

        // Activate only once throughout the game.

        bool activated = progress.ActivatePharaohCurse();

        if (!activated)
        {
            Debug.Log("Pharaoh Curse was already activated.");
            return;
        }

        knightHealth.TakeDamage(curseDamage);

        Debug.Log(
            "PHARAOH CURSE ACTIVATED! -" +
            curseDamage + " HP!"
        );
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
                    "SUN AMULET OF RA: Damage bonus is handled by KnightController."
                );

                break;

            case EgyptArtifactChoice.EyeOfHorus:

                Debug.Log(
                    "EYE OF HORUS: Artifact bonus is handled by KnightController."
                );

                break;

            default:

                Debug.Log("No Egyptian artifact selected.");

                break;
        }
    }
}

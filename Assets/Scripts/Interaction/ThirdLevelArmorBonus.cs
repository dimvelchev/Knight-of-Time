
using UnityEngine;

public class ThirdLevelArmorBonus : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private KnightHealth playerHealth;

    [Tooltip("Assign the GameObject that contains the boss health script.")]
    [SerializeField] private GameObject bossHealthObject;

    [Header("Armor Bonus")]
    [SerializeField] private int bonusHealth = 50;

    private bool bonusApplied;

    private void Start()
    {
        ApplyArmorBonus();
    }

    public void ApplyArmorBonus()
    {
        if (bonusApplied)
            return;

        GameProgressManager progress =
            GameProgressManager.Instance;

        if (progress == null)
        {
            Debug.LogError(
                "ThirdLevelArmorBonus: GameProgressManager missing!"
            );
            return;
        }

        // PLAYER WON THE VIKING ARMOR
        if (progress.PlayerHasArmor)
        {
            if (playerHealth == null)
            {
                Debug.LogError(
                    "Player KnightHealth is not assigned!"
                );
                return;
            }

            playerHealth.IncreaseMaxHealth(bonusHealth, true);

            bonusApplied = true;

            Debug.Log(
                "VIKING ARMOR BONUS: PLAYER +" +
                bonusHealth + " HP!"
            );

            return;
        }

        // BOSS WON THE VIKING ARMOR
        if (progress.BossHasArmor)
        {
            if (bossHealthObject == null)
            {
                Debug.LogError(
                    "Boss Health Object is not assigned!"
                );
                return;
            }

            bossHealthObject.SendMessage(
                "IncreaseMaxHealth",
                bonusHealth,
                SendMessageOptions.DontRequireReceiver
            );

            bonusApplied = true;

            Debug.Log(
                "VIKING ARMOR BONUS: BOSS +" +
                bonusHealth + " HP!"
            );

            return;
        }

        Debug.LogWarning(
            "No Viking Armor owner recorded. No bonus applied."
        );
    }
}


using System.Collections;
using TMPro;
using UnityEngine;

public class PharaohCursePopup : MonoBehaviour
{
    [Header("UI References")]
    [SerializeField] private GameObject cursePanel;
    [SerializeField] private TMP_Text curseText;

    [Header("References")]
    [SerializeField] private KnightHealth knightHealth;
    [SerializeField] private MedievalLevelManager levelManager;

    [Header("Curse Settings")]
    [SerializeField] private int curseDamage = 30;
    [SerializeField] private float popupDuration = 3f;

    private bool sequenceStarted;

    private void Awake()
    {
        if (cursePanel != null)
            cursePanel.SetActive(false);

        if (knightHealth == null)
            knightHealth = FindFirstObjectByType<KnightHealth>();

        if (levelManager == null)
            levelManager =
                FindFirstObjectByType<MedievalLevelManager>();
    }

    // CALLED AFTER FAIRY DIALOGUE

    public void PlayAfterDialogue()
    {
        if (sequenceStarted)
            return;

        sequenceStarted = true;

        GameProgressManager progress =
            GameProgressManager.Instance;

        // Check if player has Pharaoh Curse.

        if (progress == null ||
            !progress.HasPharaohCurse)
        {
            Debug.Log("NO PHARAOH CURSE - STARTING BATTLE!");

            StartBattle();

            return;
        }

        // Activate curse only once.

        if (!progress.ActivatePharaohCurse())
        {
            Debug.Log("CURSE ALREADY ACTIVATED!");

            StartBattle();

            return;
        }

        Debug.Log("PHARAOH CURSE DETECTED!");

        StartCoroutine(CurseSequence());
    }

    // CURSE SEQUENCE

    private IEnumerator CurseSequence()
    {
        if (curseText != null)
        {
            curseText.text =
                "THE PHARAOH'S CURSE!\n\n" +
                "The ancient curse has followed you!\n" +
                "You lose " + curseDamage + " HP!";
        }

        if (cursePanel != null)
            cursePanel.SetActive(true);

        Debug.Log("PHARAOH CURSE POPUP SHOWN!");

        // Keep the popup visible even while time is frozen.

        yield return new WaitForSecondsRealtime(
            popupDuration
        );

        if (cursePanel != null)
            cursePanel.SetActive(false);

        // Start gameplay first so lethal damage
        // can correctly trigger Game Over.

        StartBattle();

        // Apply curse damage.

        if (knightHealth != null)
        {
            knightHealth.TakeDamage(curseDamage);

            Debug.Log(
                "PHARAOH CURSE DAMAGE: -" +
                curseDamage + " HP!"
            );
        }
        else
        {
            Debug.LogError(
                "KnightHealth reference is missing!"
            );
        }
    }

    // START BATTLE

    private void StartBattle()
    {
        if (levelManager != null)
        {
            levelManager.StartLevel();
        }
        else
        {
            Debug.LogError(
                "MedievalLevelManager not found!"
            );
        }
    }
}

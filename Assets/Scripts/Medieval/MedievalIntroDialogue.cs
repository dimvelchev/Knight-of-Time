
using System.Collections;
using TMPro;
using UnityEngine;

#if ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem;
#endif

public class MedievalIntroDialogue : MonoBehaviour
{
    [Header("UI References")]
    [SerializeField] private GameObject dialoguePanel;
    [SerializeField] private TMP_Text speakerName;
    [SerializeField] private TMP_Text dialogueText;

    [Header("Level Manager")]
    [SerializeField] private MedievalLevelManager levelManager;

    [Header("Pharaoh Curse Popup")]
    [SerializeField] private GameObject pharaohCursePopup;
    [SerializeField] private KnightHealth knightHealth;

    [SerializeField] private int curseDamage = 30;
    [SerializeField] private float popupDuration = 2.5f;
    [SerializeField] private float damageDelay = 0.5f;

    [Header("Dialogue Settings")]
    [SerializeField] private float typingSpeed = 0.035f;
    [SerializeField] private string fairyName = "FAIRY";

    [Header("Story")]
    [TextArea(3, 5)]
    [SerializeField] private string[] dialogueLines =
    {
        "Welcome, Knight! We have arrived in the medieval age.",
        "A powerful Dark Sorcerer has taken control of this kingdom.",
        "His corrupted archers guard the fortress. Keep moving to avoid their arrows.",
        "Be careful when approaching the sorcerer. His dark magic is extremely dangerous.",
        "The weaker he becomes, the more dangerous his magic will grow.",
        "Defeat the Dark Sorcerer and restore peace to this kingdom.",
        "Good luck, Knight!"
    };

    private int currentLine;
    private bool dialogueActive;
    private bool isTyping;

    private Coroutine typingCoroutine;

    private void Awake()
    {
        if (dialoguePanel != null &&
            dialoguePanel != gameObject)
        {
            dialoguePanel.SetActive(false);
        }

        if (pharaohCursePopup != null)
            pharaohCursePopup.SetActive(false);

        if (knightHealth == null)
            knightHealth = FindFirstObjectByType<KnightHealth>();

        if (levelManager == null)
            levelManager = FindFirstObjectByType<MedievalLevelManager>();
    }

    private void Start()
    {
        StartDialogue();
    }

    private void Update()
    {
        if (!dialogueActive)
            return;

        if (ContinuePressed())
        {
            if (isTyping)
                CompleteCurrentLine();
            else
                NextLine();
        }
    }

    // START DIALOGUE

    public void StartDialogue()
    {
        if (dialogueActive)
            return;

        if (levelManager != null)
            levelManager.BeginIntro();
        else
            Debug.LogError("Level Manager is missing!");

        if (dialogueLines == null ||
            dialogueLines.Length == 0)
        {
            EndDialogue();
            return;
        }

        currentLine = 0;
        dialogueActive = true;

        if (dialoguePanel != null)
            dialoguePanel.SetActive(true);

        if (speakerName != null)
            speakerName.text = fairyName;

        ShowCurrentLine();
    }

    // SHOW LINE

    private void ShowCurrentLine()
    {
        if (typingCoroutine != null)
            StopCoroutine(typingCoroutine);

        typingCoroutine = StartCoroutine(
            TypeLine(dialogueLines[currentLine])
        );
    }

    // TYPEWRITER

    private IEnumerator TypeLine(string line)
    {
        isTyping = true;

        if (dialogueText != null)
            dialogueText.text = "";

        foreach (char letter in line)
        {
            if (dialogueText != null)
                dialogueText.text += letter;

            yield return new WaitForSecondsRealtime(
                Mathf.Max(0.001f, typingSpeed)
            );
        }

        if (dialogueText != null)
            dialogueText.text = line;

        isTyping = false;
        typingCoroutine = null;
    }

    // COMPLETE LINE

    private void CompleteCurrentLine()
    {
        if (!isTyping)
            return;

        if (typingCoroutine != null)
            StopCoroutine(typingCoroutine);

        if (dialogueText != null)
            dialogueText.text = dialogueLines[currentLine];

        typingCoroutine = null;
        isTyping = false;
    }

    // NEXT LINE

    public void NextLine()
    {
        if (!dialogueActive || isTyping)
            return;

        currentLine++;

        if (currentLine >= dialogueLines.Length)
        {
            EndDialogue();
            return;
        }

        ShowCurrentLine();
    }

    // END DIALOGUE

    private void EndDialogue()
    {
        if (!dialogueActive)
            return;

        if (typingCoroutine != null)
            StopCoroutine(typingCoroutine);

        typingCoroutine = null;

        dialogueActive = false;
        isTyping = false;

        if (dialoguePanel != null)
            dialoguePanel.SetActive(false);

        Debug.Log("FAIRY DIALOGUE FINISHED!");

        StartCoroutine(ShowCurseAndStartBattle());
    }

    // PHARAOH CURSE SEQUENCE

    private IEnumerator ShowCurseAndStartBattle()
    {
        Debug.Log("PHARAOH CURSE SEQUENCE STARTED!");

        // Always show the curse.

        if (pharaohCursePopup != null)
        {
            pharaohCursePopup.SetActive(true);
            pharaohCursePopup.transform.SetAsLastSibling();
        }
        else
        {
            Debug.LogError(
                "PHARAOH CURSE POPUP IS NOT ASSIGNED!"
            );
        }

        float duration = Mathf.Max(0f, popupDuration);
        float delay = Mathf.Clamp(
            damageDelay, 0f, duration
        );

        // Give the player time to see the popup.

        yield return new WaitForSecondsRealtime(delay);

        // Always deduct 30 HP.

        if (knightHealth == null)
            knightHealth = FindFirstObjectByType<KnightHealth>();

        if (knightHealth != null)
        {
            knightHealth.TakeDamage(curseDamage);

            Debug.Log(
                "PHARAOH CURSE! -" +
                curseDamage + " HP!"
            );
        }
        else
        {
            Debug.LogError(
                "KNIGHT HEALTH NOT FOUND!"
            );
        }

        // Keep popup visible.

        yield return new WaitForSecondsRealtime(
            Mathf.Max(0f, duration - delay)
        );

        if (pharaohCursePopup != null)
            pharaohCursePopup.SetActive(false);

        Debug.Log("PHARAOH CURSE POPUP HIDDEN!");

        // Do not start battle if the curse killed the player.

        if (knightHealth != null && knightHealth.IsDead)
            yield break;

        // Start battle.

        if (levelManager != null)
        {
            levelManager.StartLevel();

            Debug.Log("MEDIEVAL BATTLE STARTED!");
        }
        else
        {
            Debug.LogError("LEVEL MANAGER MISSING!");
        }
    }

    // INPUT

    private bool ContinuePressed()
    {
#if ENABLE_INPUT_SYSTEM
        return Keyboard.current != null &&
        (
            Keyboard.current.enterKey.wasPressedThisFrame ||
            Keyboard.current.numpadEnterKey.wasPressedThisFrame ||
            Keyboard.current.eKey.wasPressedThisFrame ||
            Keyboard.current.spaceKey.wasPressedThisFrame
        );
#else
        return Input.GetKeyDown(KeyCode.Return) ||
               Input.GetKeyDown(KeyCode.KeypadEnter) ||
               Input.GetKeyDown(KeyCode.E) ||
               Input.GetKeyDown(KeyCode.Space);
#endif
    }
}

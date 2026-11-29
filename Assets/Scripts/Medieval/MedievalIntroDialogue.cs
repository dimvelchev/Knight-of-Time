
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

    [Header("Pharaoh Curse UI")]
    [SerializeField] private GameObject pharaohCursePanel;
    [SerializeField] private KnightHealth knightHealth;

    [Header("Curse Settings")]
    [SerializeField] private int curseDamage = 30;
    [SerializeField] private float cursePopupDuration = 3f;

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
    private bool endingStarted;

    private Coroutine typingCoroutine;
    private Coroutine curseCoroutine;

    // INITIALIZATION

    private void Awake()
    {
        if (dialoguePanel != null &&
            dialoguePanel != gameObject)
        {
            dialoguePanel.SetActive(false);
        }

        if (pharaohCursePanel != null)
            pharaohCursePanel.SetActive(false);

        if (levelManager == null)
            levelManager =
                FindFirstObjectByType<MedievalLevelManager>();

        if (knightHealth == null)
            knightHealth =
                FindFirstObjectByType<KnightHealth>();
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

    // COMPLETE CURRENT LINE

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
        if (!dialogueActive || endingStarted)
            return;

        endingStarted = true;

        if (typingCoroutine != null)
            StopCoroutine(typingCoroutine);

        typingCoroutine = null;

        dialogueActive = false;
        isTyping = false;

        if (dialoguePanel != null)
            dialoguePanel.SetActive(false);

        Debug.Log("FAIRY DIALOGUE FINISHED!");

        curseCoroutine = StartCoroutine(
            CheckPharaohCurse()
        );
    }

    // PHARAOH CURSE CHECK

    private IEnumerator CheckPharaohCurse()
    {
        GameProgressManager progress =
            GameProgressManager.Instance;

        if (progress == null)
        {
            Debug.LogError("GameProgressManager missing!");

            StartBattle();
            yield break;
        }

        // No curse - start battle normally.

        if (!progress.HasPharaohCurse)
        {
            Debug.Log("NO PHARAOH CURSE!");

            StartBattle();
            yield break;
        }

        // Activate curse only once.

        if (!progress.ActivatePharaohCurse())
        {
            Debug.Log("PHARAOH CURSE ALREADY ACTIVATED!");

            StartBattle();
            yield break;
        }

        Debug.Log("PHARAOH CURSE DETECTED!");

        // Show the actual UI GameObject.

        if (pharaohCursePanel != null)
        {
            pharaohCursePanel.SetActive(true);
        }
        else
        {
            Debug.LogError("Pharaoh Curse Panel is missing!");
        }

        // Wait even when Time.timeScale is zero.

        yield return new WaitForSecondsRealtime(
            cursePopupDuration
        );

        // Hide popup.

        if (pharaohCursePanel != null)
            pharaohCursePanel.SetActive(false);

        // Start battle.

        StartBattle();

        // Apply exactly 30 damage.

        if (knightHealth != null)
        {
            knightHealth.TakeDamage(curseDamage);

            Debug.Log(
                "PHARAOH CURSE: -" +
                curseDamage + " HP!"
            );
        }
        else
        {
            Debug.LogError("KnightHealth missing!");
        }

        curseCoroutine = null;
    }

    // START BATTLE

    private void StartBattle()
    {
        if (levelManager != null)
        {
            levelManager.StartLevel();

            Debug.Log("MEDIEVAL BATTLE STARTED!");
        }
        else
        {
            Debug.LogError("Level Manager missing!");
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

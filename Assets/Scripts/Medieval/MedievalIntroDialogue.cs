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

    private void Update()
    {
        if (!dialogueActive)
            return;

        if (ContinuePressed())
        {
            NextLine();
        }
    }

    public void StartDialogue()
    {
        if (dialogueActive)
            return;

        if (dialogueLines == null ||
            dialogueLines.Length == 0)
        {
            EndDialogue();
            return;
        }

        currentLine = 0;
        dialogueActive = true;

        dialoguePanel.SetActive(true);
        speakerName.text = fairyName;

        ShowCurrentLine();
    }

    private void ShowCurrentLine()
    {
        if (typingCoroutine != null)
            StopCoroutine(typingCoroutine);

        typingCoroutine = StartCoroutine(
            TypeLine(dialogueLines[currentLine])
        );
    }

    private IEnumerator TypeLine(string line)
    {
        isTyping = true;

        dialogueText.text = "";

        foreach (char letter in line)
        {
            dialogueText.text += letter;

            yield return new WaitForSecondsRealtime(
                Mathf.Max(0f, typingSpeed)
            );
        }

        isTyping = false;
        typingCoroutine = null;
    }

    public void NextLine()
    {
        if (!dialogueActive)
            return;

        if (isTyping)
        {
            if (typingCoroutine != null)
                StopCoroutine(typingCoroutine);

            dialogueText.text =
                dialogueLines[currentLine];

            typingCoroutine = null;
            isTyping = false;

            return;
        }

        currentLine++;

        if (currentLine >= dialogueLines.Length)
        {
            EndDialogue();
            return;
        }

        ShowCurrentLine();
    }

    private void EndDialogue()
    {
        if (typingCoroutine != null)
            StopCoroutine(typingCoroutine);

        typingCoroutine = null;

        dialogueActive = false;
        isTyping = false;

        dialoguePanel.SetActive(false);

        if (levelManager != null)
            levelManager.StartLevel();
    }

    private bool ContinuePressed()
    {
#if ENABLE_INPUT_SYSTEM
        return Keyboard.current != null &&
        (
            Keyboard.current.eKey.wasPressedThisFrame ||
            Keyboard.current.enterKey.wasPressedThisFrame
        );
#else
        return Input.GetKeyDown(KeyCode.E) ||
               Input.GetKeyDown(KeyCode.Return);
#endif
    }
}
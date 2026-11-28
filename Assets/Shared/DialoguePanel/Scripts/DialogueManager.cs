
using System.Collections;
using UnityEngine;
using UnityEngine.Events;
using TMPro;

#if ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem;
#endif

public class DialogueManager : MonoBehaviour
{
    [Header("UI References")]
    [SerializeField] private GameObject dialoguePanel;
    [SerializeField] private TMP_Text speakerName;
    [SerializeField] private TMP_Text dialogueText;

    [Header("Dialogue Settings")]
    [SerializeField] private string speaker = "FAIRY";

    [TextArea(2, 5)]
    [SerializeField] private string[] sentences;

    [SerializeField] private float typingSpeed = 0.025f;
    [SerializeField] private bool autoStart = true;

    [Header("Knight")]
    [SerializeField] private KnightController knight;

    [Header("Events")]
    public UnityEvent OnDialogueFinished = new UnityEvent();

    private int currentIndex;
    private bool isTyping;
    private bool isDialogueActive;
    private bool knightWasControllable;

    private Coroutine typingCoroutine;

    private void Start()
    {
        dialoguePanel.SetActive(false);

        if (autoStart)
            StartDialogue();
    }

    private void Update()
    {
        if (!isDialogueActive)
            return;

#if ENABLE_INPUT_SYSTEM
        if (Keyboard.current != null &&
            (Keyboard.current.enterKey.wasPressedThisFrame ||
             Keyboard.current.numpadEnterKey.wasPressedThisFrame))
        {
            NextSentence();
        }
#elif ENABLE_LEGACY_INPUT_MANAGER
        if (Input.GetKeyDown(KeyCode.Return) ||
            Input.GetKeyDown(KeyCode.KeypadEnter))
        {
            NextSentence();
        }
#endif
    }

    public void StartDialogue()
    {
        if (isDialogueActive)
            return;

        if (sentences == null || sentences.Length == 0)
        {
            OnDialogueFinished.Invoke();
            return;
        }

        currentIndex = 0;
        isDialogueActive = true;

        // Disable knight movement during dialogue
        if (knight != null)
        {
            knightWasControllable = knight.CanControl;
            knight.CanControl = false;
        }

        dialoguePanel.SetActive(true);
        speakerName.text = speaker;

        ShowSentence();
    }

    private void ShowSentence()
    {
        if (typingCoroutine != null)
            StopCoroutine(typingCoroutine);

        typingCoroutine = StartCoroutine(
            TypeSentence(sentences[currentIndex])
        );
    }

    private IEnumerator TypeSentence(string sentence)
    {
        isTyping = true;

        dialogueText.text = sentence;
        dialogueText.maxVisibleCharacters = 0;
        dialogueText.ForceMeshUpdate();

        int totalCharacters =
            dialogueText.textInfo.characterCount;

        for (int i = 1; i <= totalCharacters; i++)
        {
            dialogueText.maxVisibleCharacters = i;

            yield return new WaitForSecondsRealtime(
                typingSpeed
            );
        }

        isTyping = false;
        typingCoroutine = null;
    }

    public void NextSentence()
    {
        if (!isDialogueActive)
            return;

        if (isTyping)
        {
            if (typingCoroutine != null)
                StopCoroutine(typingCoroutine);

            typingCoroutine = null;
            dialogueText.maxVisibleCharacters = int.MaxValue;
            isTyping = false;
            return;
        }

        currentIndex++;

        if (currentIndex < sentences.Length)
        {
            ShowSentence();
        }
        else
        {
            EndDialogue();
        }
    }

    public void EndDialogue()
    {
        if (!isDialogueActive)
            return;

        if (typingCoroutine != null)
            StopCoroutine(typingCoroutine);

        typingCoroutine = null;
        isTyping = false;
        isDialogueActive = false;

        dialoguePanel.SetActive(false);

        // Restore knight movement
        if (knight != null)
        {
            knight.CanControl = knightWasControllable;
        }

        OnDialogueFinished.Invoke();
    }
}

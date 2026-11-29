
using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using TMPro;

#if ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem;
#endif

public class TreasurePuzzleFlow : MonoBehaviour
{
    [Header("Puzzle")]
    [SerializeField] private GameObject puzzlePanel;

    [Header("Knight")]
    [SerializeField] private KnightController knight;
    [SerializeField] private Transform treasureEntryPoint;
    [SerializeField] private float knightEnterSpeed = 3f;

    [Header("Treasure Door")]
    [SerializeField] private EgyptDoorController treasureDoor;
    [SerializeField] private Collider2D doorCollider;
    [SerializeField] private float doorOpeningDuration = 1f;

    [Header("Ground Shake")]
    [SerializeField] private Transform shakeTarget;
    [SerializeField] private float shakeDuration = 1.5f;
    [SerializeField] private float shakeStrength = 0.08f;

    [Header("Broken Elixir")]
    [SerializeField] private GameObject elixirBottle;
    [SerializeField] private float bottleBreakDuration = 1f;

    [Header("Pharaoh Dialogue")]
    [SerializeField] private GameObject failureDialoguePanel;
    [SerializeField] private TMP_Text speakerText;
    [SerializeField] private TMP_Text dialogueText;

    [TextArea(3, 5)]
    [SerializeField]
    private string angryPharaohLine =
        "You have failed me! I will come for you!";

    [Header("Victory")]
    [SerializeField] private GameObject victoryPanel;

    [Header("Next Level")]
    [SerializeField] private string vikingsSceneName = "VikingLevel";

    [Header("Screen Transition")]
    [SerializeField] private CanvasGroup transitionGroup;
    [SerializeField] private float transitionDelay = 0.5f;
    [SerializeField] private float fadeDuration = 1f;
    [SerializeField] private float blackScreenHold = 0.3f;

    private bool resultResolved;
    private bool sequenceRunning;

    // =====================================
    // INITIALIZATION
    // =====================================

    private void Start()
    {
        if (failureDialoguePanel != null)
            failureDialoguePanel.SetActive(false);

        if (victoryPanel != null)
            victoryPanel.SetActive(false);

        // Prepare black screen transition
        if (transitionGroup != null)
        {
            transitionGroup.gameObject.SetActive(true);

            transitionGroup.alpha = 0f;
            transitionGroup.blocksRaycasts = false;
            transitionGroup.interactable = false;
        }
    }

    // =====================================
    // FREEZE KNIGHT
    // =====================================

    private void FreezeKnight(bool freeze)
    {
        if (knight == null)
            return;

        knight.CanControl = !freeze;

        if (freeze)
        {
            Rigidbody2D rb =
                knight.GetComponent<Rigidbody2D>();

            if (rb != null)
                rb.linearVelocity = Vector2.zero;
        }
    }

    // =====================================
    // PUZZLE FAILURE
    // =====================================

    public void OnPuzzleTimeExpired()
    {
        if (resultResolved || sequenceRunning)
            return;

        resultResolved = true;

        StartCoroutine(FailureSequence());
    }

    private IEnumerator FailureSequence()
    {
        sequenceRunning = true;

        FreezeKnight(true);

        if (puzzlePanel != null)
            puzzlePanel.SetActive(false);

        // SAVE FAILURE
        if (GameProgressManager.Instance != null)
        {
            GameProgressManager.Instance.MarkElixirBottleBroken();

            GameProgressManager.Instance.MarkTreasurePuzzleFailed();
        }
        else
        {
            Debug.LogError("GameProgressManager is missing!");
        }

        // GROUND SHAKE
        yield return StartCoroutine(ShakeGround());

        // BOTTLE BREAK
        yield return StartCoroutine(BreakBottle());

        // PHARAOH DIALOGUE
        if (failureDialoguePanel != null)
            failureDialoguePanel.SetActive(true);

        if (speakerText != null)
            speakerText.text = "PHARAOH";

        if (dialogueText != null)
            dialogueText.text = angryPharaohLine;

        Debug.Log("PHARAOH FAILURE DIALOGUE SHOWN!");

        // WAIT FOR ENTER
        yield return null;

        while (!NextPressed())
            yield return null;

        // CLOSE DIALOGUE
        if (failureDialoguePanel != null)
            failureDialoguePanel.SetActive(false);

        FreezeKnight(true);

        Debug.Log("EGYPT FAILED - STARTING TRANSITION!");

        // FADE TO BLACK AND LOAD VIKINGS
        yield return StartCoroutine(LoadVikingsWithFade());
    }

    // =====================================
    // LOAD VIKINGS WITH FADE
    // =====================================

    private IEnumerator LoadVikingsWithFade()
    {
        // Check scene
        if (string.IsNullOrEmpty(vikingsSceneName))
        {
            Debug.LogError("Vikings scene name is empty!");
            yield break;
        }

        if (!Application.CanStreamedLevelBeLoaded(vikingsSceneName))
        {
            Debug.LogError(
                "VIKINGS SCENE NOT FOUND! Check Build Profiles: "
                + vikingsSceneName
            );

            yield break;
        }

        // Short delay
        yield return new WaitForSecondsRealtime(transitionDelay);

        if (transitionGroup != null)
        {
            // Activate transition panel
            transitionGroup.gameObject.SetActive(true);

            transitionGroup.transform.SetAsLastSibling();

            transitionGroup.alpha = 0f;
            transitionGroup.blocksRaycasts = true;
            transitionGroup.interactable = true;

            Debug.Log("FADE TRANSITION STARTED!");

            // FADE TO BLACK
            if (fadeDuration <= 0f)
            {
                transitionGroup.alpha = 1f;
            }
            else
            {
                float elapsed = 0f;

                while (elapsed < fadeDuration)
                {
                    elapsed += Time.unscaledDeltaTime;

                    float progress =
                        Mathf.Clamp01(elapsed / fadeDuration);

                    transitionGroup.alpha = progress;

                    yield return null;
                }

                transitionGroup.alpha = 1f;
            }

            Debug.Log("SCREEN COMPLETELY BLACK!");
        }
        else
        {
            Debug.LogWarning(
                "Transition Group is not assigned! Loading without fade."
            );
        }

        // HOLD BLACK SCREEN
        yield return new WaitForSecondsRealtime(blackScreenHold);

        Debug.Log("LOADING VIKING LEVEL!");

        // LOAD NEXT SCENE
        SceneManager.LoadScene(vikingsSceneName);
    }

    // =====================================
    // GROUND SHAKE
    // =====================================

    private IEnumerator ShakeGround()
    {
        if (shakeTarget == null)
        {
            Debug.LogWarning("Shake Target is missing!");
            yield break;
        }

        Vector3 startPosition =
            shakeTarget.localPosition;

        float elapsed = 0f;

        while (elapsed < shakeDuration)
        {
            elapsed += Time.unscaledDeltaTime;

            Vector2 offset =
                Random.insideUnitCircle * shakeStrength;

            shakeTarget.localPosition =
                startPosition +
                new Vector3(offset.x, offset.y, 0f);

            yield return null;
        }

        shakeTarget.localPosition = startPosition;
    }

    // =====================================
    // BOTTLE BREAK
    // =====================================

    private IEnumerator BreakBottle()
    {
        if (elixirBottle == null)
        {
            Debug.LogWarning("Elixir Bottle is missing!");
            yield break;
        }

        Transform bottle = elixirBottle.transform;

        Vector3 originalScale = bottle.localScale;

        Quaternion originalRotation = bottle.localRotation;

        Graphic uiGraphic =
            elixirBottle.GetComponentInChildren<Graphic>(true);

        SpriteRenderer sprite =
            elixirBottle.GetComponentInChildren<SpriteRenderer>(true);

        Color originalColor = Color.white;

        if (uiGraphic != null)
            originalColor = uiGraphic.color;
        else if (sprite != null)
            originalColor = sprite.color;

        float elapsed = 0f;

        while (elapsed < bottleBreakDuration)
        {
            elapsed += Time.unscaledDeltaTime;

            float progress =
                Mathf.Clamp01(elapsed / bottleBreakDuration);

            // SHAKE AND ROTATE
            float rotation =
                Mathf.Sin(elapsed * 35f) *
                15f * (1f - progress);

            bottle.localRotation =
                originalRotation *
                Quaternion.Euler(0f, 0f, rotation);

            // SHRINK
            float scale =
                Mathf.Lerp(1f, 0f, progress);

            bottle.localScale =
                originalScale * scale;

            // FADE UI IMAGE
            if (uiGraphic != null)
            {
                Color color = originalColor;

                color.a = 1f - progress;

                uiGraphic.color = color;
            }

            // FADE SPRITE RENDERER
            if (sprite != null)
            {
                Color color = originalColor;

                color.a = 1f - progress;

                sprite.color = color;
            }

            yield return null;
        }

        bottle.localScale = Vector3.zero;

        elixirBottle.SetActive(false);
    }

    // =====================================
    // PUZZLE SUCCESS
    // =====================================

    public void OnPuzzleSolved()
    {
        if (resultResolved || sequenceRunning)
            return;

        resultResolved = true;

        StartCoroutine(SuccessSequence());
    }

    private IEnumerator SuccessSequence()
    {
        sequenceRunning = true;

        // FREEZE KNIGHT
        FreezeKnight(true);

        // CLOSE PUZZLE
        if (puzzlePanel != null)
            puzzlePanel.SetActive(false);

        Debug.Log("PUZZLE SOLVED - OPENING DOOR!");

        // SAVE SUCCESS
        if (GameProgressManager.Instance != null)
        {
            GameProgressManager.Instance.MarkTreasurePuzzleCompleted();
        }

        // OPEN TREASURE DOOR
        if (treasureDoor != null)
        {
            treasureDoor.OpenDoor();
        }
        else
        {
            Debug.LogError("Treasure Door is missing!");
        }

        // WAIT FOR DOOR ANIMATION
        yield return new WaitForSecondsRealtime(
            doorOpeningDuration
        );

        // DISABLE DOOR COLLIDER
        if (doorCollider != null)
            doorCollider.enabled = false;

        // WAIT ANOTHER 2 SECONDS
        yield return new WaitForSecondsRealtime(2f);

        // HIDE KNIGHT
        if (knight != null)
            knight.gameObject.SetActive(false);

        // SHOW VICTORY PANEL
        if (victoryPanel != null)
        {
            victoryPanel.SetActive(true);

            victoryPanel.transform.SetAsLastSibling();

            Debug.Log("VICTORY PANEL SHOWN!");
        }
        else
        {
            Debug.LogError("VICTORY PANEL IS NOT ASSIGNED!");
        }

        sequenceRunning = false;
    }

    // =====================================
    // INPUT
    // =====================================

    private bool NextPressed()
    {
#if ENABLE_INPUT_SYSTEM
        var kb = Keyboard.current;

        return kb != null &&
            (kb.enterKey.wasPressedThisFrame ||
             kb.eKey.wasPressedThisFrame ||
             kb.spaceKey.wasPressedThisFrame);
#else
        return Input.GetKeyDown(KeyCode.Return) ||
               Input.GetKeyDown(KeyCode.E) ||
               Input.GetKeyDown(KeyCode.Space);
#endif
    }
}

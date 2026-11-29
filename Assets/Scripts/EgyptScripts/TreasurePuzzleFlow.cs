
using System.Collections;
using UnityEngine;
using UnityEngine.UI;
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
        "You have failed me! You did not bring me the Elixir of Eternal Life! You will pay for this! I swear I will have my revenge!";

    [Header("Victory")]
    [SerializeField] private GameObject victoryPanel;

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
    }

    // =====================================
    // FREEZE KNIGHT
    // =====================================

    private void FreezeKnight(bool freeze)
    {
        if (knight == null)
            return;

        knight.CanControl = !freeze;

        Rigidbody2D rb =
            knight.GetComponent<Rigidbody2D>();

        if (freeze && rb != null)
            rb.linearVelocity = Vector2.zero;
    }

    // =====================================
    // PUZZLE FAILURE
    // =====================================

    public void OnPuzzleTimeExpired()
    {
        if (resultResolved || sequenceRunning)
            return;

        resultResolved = true;
        sequenceRunning = true;

        StartCoroutine(FailureSequence());
    }

    private IEnumerator FailureSequence()
    {
        FreezeKnight(true);

        if (puzzlePanel != null)
            puzzlePanel.SetActive(false);

        // SAVE FAILURE AND PHARAOH CURSE

        if (GameProgressManager.Instance != null)
        {
            GameProgressManager.Instance.MarkTreasurePuzzleFailed();

            Debug.Log("PHARAOH CURSE SAVED!");
        }
        else
        {
            Debug.LogError(
                "GameProgressManager is missing!"
            );
        }

        // GROUND SHAKE

        yield return StartCoroutine(ShakeGround());

        // BOTTLE BREAK

        yield return StartCoroutine(BreakBottle());

        // PHARAOH DIALOGUE

        if (failureDialoguePanel != null)
        {
            failureDialoguePanel.SetActive(true);

            if (speakerText != null)
                speakerText.text = "PHARAOH";

            if (dialogueText != null)
                dialogueText.text = angryPharaohLine;

            // Wait for player input.

            yield return null;

            while (!NextPressed())
                yield return null;

            failureDialoguePanel.SetActive(false);
        }

        FreezeKnight(false);

        sequenceRunning = false;

        Debug.Log("TREASURE FAILURE COMPLETED!");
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

        Quaternion originalRotation =
            bottle.localRotation;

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

            float rotation =
                Mathf.Sin(elapsed * 35f) *
                15f * (1f - progress);

            bottle.localRotation =
                originalRotation *
                Quaternion.Euler(0f, 0f, rotation);

            float scale = Mathf.Lerp(1f, 0f, progress);

            bottle.localScale =
                originalScale * scale;

            if (uiGraphic != null)
            {
                Color color = originalColor;
                color.a = 1f - progress;
                uiGraphic.color = color;
            }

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
        sequenceRunning = true;

        StartCoroutine(SuccessSequence());
    }

    private IEnumerator SuccessSequence()
    {
        FreezeKnight(true);

        if (puzzlePanel != null)
            puzzlePanel.SetActive(false);

        // SAVE SUCCESSFUL PUZZLE

        if (GameProgressManager.Instance != null)
        {
            GameProgressManager.Instance.MarkTreasurePuzzleCompleted();

            GameProgressManager.Instance.MarkPharaohQuestCompleted();

            GameProgressManager.Instance.MarkEgyptLevelCompleted();

            Debug.Log("EGYPT PROGRESS SAVED!");
            Debug.Log("ELIXIR COLLECTED!");
            Debug.Log("PHARAOH QUEST COMPLETED!");
        }
        else
        {
            Debug.LogError(
                "GameProgressManager is missing!"
            );
        }

        Debug.Log("PUZZLE SOLVED - OPENING DOOR!");

        // OPEN TREASURE DOOR

        if (treasureDoor != null)
            treasureDoor.OpenDoor();

        yield return new WaitForSecondsRealtime(
            doorOpeningDuration
        );

        // DISABLE DOOR COLLIDER

        if (doorCollider != null)
            doorCollider.enabled = false;

        yield return new WaitForSecondsRealtime(2f);

        // HIDE KNIGHT

        if (knight != null)
            knight.gameObject.SetActive(false);

        // SHOW VICTORY PANEL

        if (victoryPanel != null)
        {
            victoryPanel.SetActive(true);

            victoryPanel.transform.SetAsLastSibling();

            CanvasGroup[] groups =
                victoryPanel.GetComponentsInChildren<CanvasGroup>(true);

            foreach (CanvasGroup group in groups)
            {
                group.alpha = 1f;
                group.interactable = true;
                group.blocksRaycasts = true;
            }

            Canvas parentCanvas =
                victoryPanel.GetComponentInParent<Canvas>(true);

            if (parentCanvas == null)
            {
                Debug.LogError(
                    "VICTORY PANEL IS NOT INSIDE A CANVAS!"
                );
            }
            else
            {
                Debug.Log(
                    "VICTORY CANVAS: " +
                    parentCanvas.name
                );
            }

            Debug.Log("VICTORY PANEL SHOWN!");
        }
        else
        {
            Debug.LogError(
                "VICTORY PANEL IS NOT ASSIGNED!"
            );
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
        (
            kb.enterKey.wasPressedThisFrame ||
            kb.numpadEnterKey.wasPressedThisFrame ||
            kb.eKey.wasPressedThisFrame ||
            kb.spaceKey.wasPressedThisFrame
        );
#else
        return Input.GetKeyDown(KeyCode.Return) ||
               Input.GetKeyDown(KeyCode.KeypadEnter) ||
               Input.GetKeyDown(KeyCode.E) ||
               Input.GetKeyDown(KeyCode.Space);
#endif
    }
}

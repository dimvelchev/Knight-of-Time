
using System.Collections;
using UnityEngine;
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
        "Ти се провали! Не ми донесе еликсира на вечния живот! Ще си платиш за това! Кълна се, че ще си отмъстя!";

    [Header("Victory")]
    [SerializeField] private GameObject victoryPanel;

    private bool resultResolved;
    private bool sequenceRunning;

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

        // Save failure for next level
        PlayerPrefs.SetInt("Egypt_ElixirBottleBroken", 1);
        PlayerPrefs.SetInt("Egypt_SerumCollected", 0);
        PlayerPrefs.SetInt("Egypt_TreasurePuzzleCompleted", 0);
        PlayerPrefs.Save();

        // Ground shake
        yield return StartCoroutine(ShakeGround());

        // Bottle breaks
        yield return StartCoroutine(BreakBottle());

        // Pharaoh dialogue
        if (failureDialoguePanel != null)
            failureDialoguePanel.SetActive(true);

        if (speakerText != null)
            speakerText.text = "ФАРАОН";

        if (dialogueText != null)
            dialogueText.text = angryPharaohLine;

        // Wait for player input
        yield return null;

        while (!NextPressed())
            yield return null;

        if (failureDialoguePanel != null)
            failureDialoguePanel.SetActive(false);

        FreezeKnight(false);

        sequenceRunning = false;

        Debug.Log("TREASURE FAILURE COMPLETED!");
    }

    // =====================================
    // GROUND SHAKE ANIMATION
    // =====================================

    private IEnumerator ShakeGround()
    {
        if (shakeTarget == null)
            yield break;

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
    // BOTTLE BREAK ANIMATION
    // =====================================

    private IEnumerator BreakBottle()
    {
        if (elixirBottle == null)
            yield break;

        Transform bottle =
            elixirBottle.transform;

        Vector3 originalScale = bottle.localScale;
        Quaternion originalRotation = bottle.localRotation;

        SpriteRenderer sprite =
            elixirBottle.GetComponentInChildren<SpriteRenderer>();

        Color originalColor = Color.white;

        if (sprite != null)
            originalColor = sprite.color;

        float elapsed = 0f;

        while (elapsed < bottleBreakDuration)
        {
            elapsed += Time.unscaledDeltaTime;

            float progress =
                Mathf.Clamp01(elapsed / bottleBreakDuration);

            // Shake and rotate
            float rotation =
                Mathf.Sin(elapsed * 35f) *
                15f * (1f - progress);

            bottle.localRotation =
                originalRotation *
                Quaternion.Euler(0f, 0f, rotation);

            // Shrink bottle
            float scale =
                Mathf.Lerp(1f, 0f, progress);

            bottle.localScale =
                originalScale * scale;

            // Fade out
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

        FreezeKnight(true);

        if (puzzlePanel != null)
            puzzlePanel.SetActive(false);

        // Save success for next level
        PlayerPrefs.SetInt("Egypt_ElixirBottleBroken", 0);
        PlayerPrefs.SetInt("Egypt_SerumCollected", 1);
        PlayerPrefs.SetInt("Egypt_TreasurePuzzleCompleted", 1);
        PlayerPrefs.Save();

        // Open treasure door
        if (treasureDoor != null)
        {
            treasureDoor.OpenDoor();
        }
        else
        {
            Debug.LogError("Treasure Door is missing!");
        }

        yield return new WaitForSecondsRealtime(
            doorOpeningDuration
        );

        if (doorCollider != null)
            doorCollider.enabled = false;

        // Knight enters treasure room
        if (knight != null && treasureEntryPoint != null)
        {
            while (Vector3.Distance(
                knight.transform.position,
                treasureEntryPoint.position) > 0.03f)
            {
                knight.transform.position =
                    Vector3.MoveTowards(
                        knight.transform.position,
                        treasureEntryPoint.position,
                        knightEnterSpeed *
                        Time.unscaledDeltaTime
                    );

                yield return null;
            }

            knight.transform.position =
                treasureEntryPoint.position;
        }

        // Show victory panel
        if (victoryPanel != null)
            victoryPanel.SetActive(true);

        Debug.Log("TREASURE VICTORY COMPLETED!");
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

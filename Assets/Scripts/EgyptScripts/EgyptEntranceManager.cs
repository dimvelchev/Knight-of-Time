
using System.Collections;
using UnityEngine;

public class EgyptEntranceManager : MonoBehaviour
{
    [Header("Entrance Doors")]
    [SerializeField] private EgyptDoorController topDoorAnimation;
    [SerializeField] private EgyptDoorController bottomDoorAnimation;

    [Header("Room Switching")]
    [SerializeField] private GameObject startScene;
    [SerializeField] private GameObject labyrinthScene;
    [SerializeField] private CanvasGroup blackScreen;

    [Header("Knight")]
    [SerializeField] private Transform knight;
    [SerializeField] private KnightController knightController;
    [SerializeField] private Transform dungeonSpawnPoint;

    [Header("Transition Timing")]
    [SerializeField] private float doorOpeningWait = 1f;
    [SerializeField] private float fadeDuration = 1f;
    [SerializeField] private float blackHoldDuration = 1f;

    private bool transitioning;

    private void Awake()
    {
        if (blackScreen != null)
        {
            blackScreen.alpha = 0f;
            blackScreen.blocksRaycasts = false;
            blackScreen.interactable = false;
        }
    }

    // ---------- TOP DOOR: EYE OF HORUS ----------

    public void EnterTopDoor()
    {
        if (GameProgressManager.Instance == null)
            return;

        if (!GameProgressManager.Instance.PharaohQuestCompleted)
            return;

        BeginEntrance(
            topDoorAnimation,
            EgyptArtifactChoice.EyeOfHorus
        );
    }

    // ---------- BOTTOM DOOR: SUN AMULET OF RA ----------

    public void EnterBottomDoor()
    {
        if (GameProgressManager.Instance == null)
            return;

        if (!GameProgressManager.Instance.PharaohQuestCompleted)
            return;

        BeginEntrance(
            bottomDoorAnimation,
            EgyptArtifactChoice.SunAmuletOfRa
        );
    }

    // ---------- START ENTRANCE ----------

    private void BeginEntrance(
        EgyptDoorController door,
        EgyptArtifactChoice choice)
    {
        if (transitioning)
            return;

        if (door == null)
        {
            Debug.LogError("Entrance door is missing!");
            return;
        }

        if (startScene == null ||
            labyrinthScene == null ||
            blackScreen == null ||
            knight == null ||
            dungeonSpawnPoint == null)
        {
            Debug.LogError(
                "EgyptEntranceManager has missing references!"
            );
            return;
        }

        transitioning = true;

        // Save artifact choice.
        if (choice == EgyptArtifactChoice.EyeOfHorus)
        {
            GameProgressManager.Instance.ChooseHorusPath();
        }
        else
        {
            GameProgressManager.Instance.ChooseRaPath();
        }

        // Stop knight movement.
        if (knightController != null)
            knightController.CanControl = false;

        // Play existing door animation.
        door.OpenDoor();

        StartCoroutine(EnterDungeon());
    }

    // ---------- DUNGEON TRANSITION ----------

    private IEnumerator EnterDungeon()
    {
        // Wait for door animation.
        yield return new WaitForSecondsRealtime(
            doorOpeningWait
        );

        // Show black screen.
        blackScreen.gameObject.SetActive(true);
        blackScreen.blocksRaycasts = true;

        yield return Fade(1f);

        // Switch rooms.
        startScene.SetActive(false);
        labyrinthScene.SetActive(true);

        // Spawn knight inside dungeon.
        Rigidbody2D rb = knight.GetComponent<Rigidbody2D>();

        if (rb != null)
        {
            rb.position = dungeonSpawnPoint.position;
            rb.linearVelocity = Vector2.zero;
        }
        else
        {
            knight.position = dungeonSpawnPoint.position;
        }

        // Hold black screen.
        yield return new WaitForSecondsRealtime(
            blackHoldDuration
        );

        // Return visibility.
        yield return Fade(0f);

        blackScreen.blocksRaycasts = false;
        blackScreen.gameObject.SetActive(false);

        // Restore knight control.
        if (knightController != null)
            knightController.CanControl = true;

        transitioning = false;

        Debug.Log("Knight entered the Egyptian dungeon!");
    }

    // ---------- FADE ANIMATION ----------

    private IEnumerator Fade(float targetAlpha)
    {
        float startAlpha = blackScreen.alpha;
        float elapsed = 0f;

        if (fadeDuration <= 0f)
        {
            blackScreen.alpha = targetAlpha;
            yield break;
        }

        while (elapsed < fadeDuration)
        {
            elapsed += Time.unscaledDeltaTime;

            float progress = Mathf.Clamp01(
                elapsed / fadeDuration
            );

            progress = Mathf.SmoothStep(
                0f, 1f, progress
            );

            blackScreen.alpha = Mathf.Lerp(
                startAlpha,
                targetAlpha,
                progress
            );

            yield return null;
        }

        blackScreen.alpha = targetAlpha;
    }
}

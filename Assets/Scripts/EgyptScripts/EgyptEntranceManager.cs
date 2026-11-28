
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

    [Header("Characters")]
    [SerializeField] private GameObject pharaohObject;
    [SerializeField] private Transform knight;
    [SerializeField] private KnightController knightController;
    [SerializeField] private Transform dungeonSpawnPoint;

    [Header("First Room Borders")]
    [SerializeField] private GameObject startBordersRoot;

    [Header("Dungeon Colliders")]
    [SerializeField] private GameObject labyrinthColliders;

    [Header("Transition Timing")]
    [SerializeField] private float doorOpeningWait = 1f;
    [SerializeField] private float fadeDuration = 1f;
    [SerializeField] private float blackHoldDuration = 1f;

    private bool transitioning = false;

    // =========================================
    // INITIALIZATION
    // =========================================

    private void Awake()
    {
        // First room borders ON.
        SetBorderColliders(startBordersRoot, true);

        // Labyrinth colliders OFF at the beginning.
        if (labyrinthColliders != null)
        {
            labyrinthColliders.SetActive(false);
        }

        // Black screen initially invisible.
        if (blackScreen != null)
        {
            blackScreen.alpha = 0f;
            blackScreen.blocksRaycasts = false;
            blackScreen.interactable = false;
        }
    }

    // =========================================
    // TOP DOOR - EYE OF HORUS
    // =========================================

    public void EnterTopDoor()
    {
        if (transitioning)
            return;

        if (!CanEnter())
            return;

        Debug.Log("TOP DOOR SELECTED - EYE OF HORUS");

        BeginEntrance(
            topDoorAnimation,
            EgyptArtifactChoice.EyeOfHorus
        );
    }

    // =========================================
    // BOTTOM DOOR - SUN AMULET OF RA
    // =========================================

    public void EnterBottomDoor()
    {
        if (transitioning)
            return;

        if (!CanEnter())
            return;

        Debug.Log("BOTTOM DOOR SELECTED - SUN AMULET OF RA");

        BeginEntrance(
            bottomDoorAnimation,
            EgyptArtifactChoice.SunAmuletOfRa
        );
    }

    // =========================================
    // CHECK PERMISSION
    // =========================================

    private bool CanEnter()
    {
        if (GameProgressManager.Instance == null)
        {
            Debug.LogError("GameProgressManager is missing!");
            return false;
        }

        if (!GameProgressManager.Instance.PharaohQuestCompleted)
        {
            Debug.Log("Pharaoh quest is not completed!");
            return false;
        }

        return true;
    }

    // =========================================
    // START ENTRANCE
    // =========================================

    private void BeginEntrance(
        EgyptDoorController door,
        EgyptArtifactChoice choice)
    {
        if (transitioning)
            return;

        if (door == null)
        {
            Debug.LogError("Selected door controller is missing!");
            return;
        }

        if (startScene == null ||
            labyrinthScene == null ||
            blackScreen == null ||
            knight == null ||
            dungeonSpawnPoint == null ||
            labyrinthColliders == null)
        {
            Debug.LogError(
                "EgyptEntranceManager has missing references!"
            );
            return;
        }

        transitioning = true;

        // SAVE PLAYER CHOICE
        if (choice == EgyptArtifactChoice.EyeOfHorus)
        {
            GameProgressManager.Instance.ChooseHorusPath();
        }
        else
        {
            GameProgressManager.Instance.ChooseRaPath();
        }

        Debug.Log(
            "Opening door: " + door.name +
            " | Artifact: " + choice
        );

        // Freeze Knight.
        if (knightController != null)
        {
            knightController.CanControl = false;
        }

        // Open the selected door.
        door.OpenDoor();

        StartCoroutine(EnterDungeon());
    }

    // =========================================
    // DUNGEON TRANSITION
    // =========================================

    private IEnumerator EnterDungeon()
    {
        // Wait for door opening animation.
        yield return new WaitForSecondsRealtime(
            doorOpeningWait
        );

        // START BLACK SCREEN
        blackScreen.gameObject.SetActive(true);
        blackScreen.blocksRaycasts = true;

        yield return Fade(1f);

        // HIDE PHARAOH
        if (pharaohObject != null)
        {
            pharaohObject.SetActive(false);

            Debug.Log("PHARAOH DISABLED!");
        }

        // SWITCH ROOMS
        startScene.SetActive(false);
        labyrinthScene.SetActive(true);

        Debug.Log("LabyrinthScene ACTIVATED!");

        // DISABLE FIRST ROOM BORDERS
        SetBorderColliders(startBordersRoot, false);

        Debug.Log("FIRST ROOM BORDERS DISABLED!");

        // =====================================
        // ACTIVATE LABYRINTH COLLIDERS
        // =====================================

        labyrinthColliders.SetActive(true);

        Physics2D.SyncTransforms();

        Debug.Log("LABYRINTH COLLIDERS ACTIVATED!");

        // =====================================
        // MOVE KNIGHT INTO DUNGEON
        // =====================================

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

        Physics2D.SyncTransforms();

        Debug.Log("KNIGHT MOVED TO DUNGEON SPAWN!");

        // HOLD BLACK SCREEN
        yield return new WaitForSecondsRealtime(
            blackHoldDuration
        );

        // FADE BACK INTO DUNGEON
        yield return Fade(0f);

        blackScreen.blocksRaycasts = false;
        blackScreen.gameObject.SetActive(false);

        // RESTORE KNIGHT CONTROL
        if (knightController != null)
        {
            knightController.CanControl = true;
        }

        transitioning = false;

        Debug.Log("DUNGEON TRANSITION COMPLETED!");
    }

    // =========================================
    // FIRST ROOM BORDER COLLIDERS
    // =========================================

    private void SetBorderColliders(
        GameObject borderRoot,
        bool enabledState)
    {
        if (borderRoot == null)
        {
            Debug.LogWarning("First room border root is not assigned!");
            return;
        }

        Collider2D[] colliders =
            borderRoot.GetComponentsInChildren<Collider2D>(true);

        foreach (Collider2D col in colliders)
        {
            col.enabled = enabledState;
        }

        Debug.Log(
            borderRoot.name +
            " | Colliders: " + colliders.Length +
            " | Enabled: " + enabledState
        );
    }

    // =========================================
    // BLACK SCREEN FADE
    // =========================================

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
                0f,
                1f,
                progress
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


using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Events;
using System.Collections.Generic;

public class EgyptEnergyPuzzle : MonoBehaviour
{
    [Header("Puzzle UI")]
    [SerializeField] private GameObject puzzlePanel;
    [SerializeField] private RectTransform puzzleGrid;
    [SerializeField] private TMP_Text timerText;
    [SerializeField] private TMP_Text resultText;
    [SerializeField] private Button unlockButton;

    [Header("Sun Sprites")]
    [SerializeField] private Sprite sunOff;
    [SerializeField] private Sprite sunOn;

    [Header("Straight Sprites")]
    [SerializeField] private Sprite straightOff;
    [SerializeField] private Sprite straightOn;

    [Header("Corner Sprites")]
    [SerializeField] private Sprite cornerOff;
    [SerializeField] private Sprite cornerOn;

    [Header("Target Sprites")]
    [SerializeField] private Sprite targetOff;
    [SerializeField] private Sprite targetOn;

    [Header("Gameplay")]
    [SerializeField] private KnightController knight;
    [SerializeField] private float timeLimit = 60f;

    [Header("Treasure Flow")]
    [SerializeField] private TreasurePuzzleFlow treasurePuzzleFlow;

    [Header("Events")]
    [SerializeField] private UnityEvent onWrongAttempt;
    [SerializeField] private UnityEvent onPuzzleSolved;

    public bool ElixirBroken { get; private set; }
    public bool IsSolved { get; private set; }

    private bool isPlaying;
    private bool hasEnded;
    private float timeLeft;

    private enum TileType
    {
        Sun,
        Straight,
        Corner,
        Target
    }

    // 0 = Up, 1 = Right, 2 = Down, 3 = Left

    private readonly TileType[] types =
    {
        TileType.Sun,
        TileType.Straight,
        TileType.Corner,

        TileType.Corner,
        TileType.Straight,
        TileType.Corner,

        TileType.Corner,
        TileType.Straight,
        TileType.Target
    };

    private readonly int[] rowOffsets = { -1, 0, 1, 0 };
    private readonly int[] colOffsets = { 0, 1, 0, -1 };

    private readonly int[] initialRotations =
    {
        0, 0, 1,
        3, 0, 2,
        2, 0, 0
    };

    private int[] rotations = new int[9];
    private bool[] powered = new bool[9];

    private Image[] tileImages = new Image[9];
    private Button[] tileButtons = new Button[9];

    // =====================================
    // INITIALIZATION
    // =====================================

    private void Start()
    {
        GenerateGrid();

        if (unlockButton != null)
            unlockButton.onClick.AddListener(CheckSolution);

        if (puzzlePanel != null)
            puzzlePanel.SetActive(false);
    }

    private void OnDestroy()
    {
        if (unlockButton != null)
            unlockButton.onClick.RemoveListener(CheckSolution);
    }

    private void Update()
    {
        if (!isPlaying || IsSolved || hasEnded || timeLimit <= 0)
            return;

        timeLeft -= Time.unscaledDeltaTime;
        timeLeft = Mathf.Max(0, timeLeft);

        UpdateTimer();

        if (timeLeft <= 0)
            TimeExpired();
    }

    // =====================================
    // OPEN PUZZLE
    // =====================================

    [ContextMenu("Open Puzzle")]
    public void OpenPuzzle()
    {
        if (!Application.isPlaying ||
            IsSolved ||
            isPlaying ||
            hasEnded)
            return;

        if (puzzlePanel == null)
        {
            Debug.LogError("Puzzle Panel is missing!");
            return;
        }

        puzzlePanel.SetActive(true);

        FreezeKnight();

        System.Array.Copy(
            initialRotations,
            rotations,
            9
        );

        timeLeft = timeLimit;
        isPlaying = true;

        SetResult("");

        UpdateTimer();
        UpdateEnergy();

        Debug.Log("EGYPT ENERGY PUZZLE STARTED!");
    }

    private void FreezeKnight()
    {
        if (knight == null)
            return;

        knight.CanControl = false;

        Rigidbody2D rb =
            knight.GetComponent<Rigidbody2D>();

        if (rb != null)
            rb.linearVelocity = Vector2.zero;
    }

    // =====================================
    // FIRST ATTEMPT - PHARAOH CURSE
    // =====================================

    private void RecordFirstAttempt(bool solved)
    {
        if (GameProgressManager.Instance == null)
        {
            Debug.LogWarning(
                "GameProgressManager is missing! " +
                "Puzzle result was not saved."
            );

            return;
        }

        if (GameProgressManager.Instance.FirstPuzzleAttemptRecorded)
            return;

        GameProgressManager.Instance.RegisterFirstPuzzleAttempt(solved);

        if (solved)
        {
            Debug.Log(
                "FIRST ATTEMPT SUCCESS! NO PHARAOH CURSE!"
            );
        }
        else
        {
            Debug.Log(
                "FIRST ATTEMPT FAILED! PHARAOH CURSE RECEIVED!"
            );
        }
    }

    // =====================================
    // TIMER FAILURE
    // =====================================

    private void TimeExpired()
    {
        if (!isPlaying || hasEnded || IsSolved)
            return;

        isPlaying = false;
        hasEnded = true;

        ElixirBroken = true;

        // Failed to solve before time expired.
        RecordFirstAttempt(false);

        SetResult("Time is up! The elixir has shattered!");

        UpdateVisuals();

        Debug.Log("PUZZLE FAILED - TIME EXPIRED!");

        if (treasurePuzzleFlow != null)
        {
            treasurePuzzleFlow.OnPuzzleTimeExpired();
        }
        else
        {
            Debug.LogError(
                "TreasurePuzzleFlow is not assigned!"
            );
        }
    }

    // =====================================
    // TILE ROTATION
    // =====================================

    private void CheckAutomaticSolution()
    {
        if (!isPlaying || IsSolved)
            return;

        for (int i = 0; i < 9; i++)
        {
            if (!powered[i])
                return;
        }

        StartCoroutine(SolvePuzzle());
    }

    private void RotateTile(int index)
    {
        if (!isPlaying || IsSolved || hasEnded)
            return;

        if (index == 0 || index == 8)
            return;

        rotations[index] =
            (rotations[index] + 1) % 4;

        SetResult("");

        UpdateEnergy();

        CheckAutomaticSolution();
    }

    private bool HasPort(int index, int direction)
    {
        int originalDirection =
            (direction - rotations[index] + 4) % 4;

        switch (types[index])
        {
            case TileType.Sun:
                return originalDirection == 1;

            case TileType.Straight:
                return originalDirection == 0 ||
                       originalDirection == 2;

            case TileType.Corner:
                return originalDirection == 0 ||
                       originalDirection == 1;

            case TileType.Target:
                return direction == 3 ||
                       direction == 0;
        }

        return false;
    }

    // =====================================
    // ENERGY CONNECTION
    // =====================================

    private void UpdateEnergy()
    {
        System.Array.Clear(
            powered,
            0,
            powered.Length
        );

        Queue<int> queue = new Queue<int>();

        powered[0] = true;
        queue.Enqueue(0);

        while (queue.Count > 0)
        {
            int current = queue.Dequeue();

            if (current == 8)
                continue;

            int row = current / 3;
            int col = current % 3;

            for (int direction = 0;
                 direction < 4;
                 direction++)
            {
                if (!HasPort(current, direction))
                    continue;

                int nextRow =
                    row + rowOffsets[direction];

                int nextCol =
                    col + colOffsets[direction];

                if (nextRow < 0 || nextRow >= 3 ||
                    nextCol < 0 || nextCol >= 3)
                    continue;

                int next = nextRow * 3 + nextCol;

                int opposite =
                    (direction + 2) % 4;

                if (powered[next])
                    continue;

                if (!HasPort(next, opposite))
                    continue;

                powered[next] = true;
                queue.Enqueue(next);
            }
        }

        UpdateVisuals();
    }

    // =====================================
    // VISUALS
    // =====================================

    private void UpdateVisuals()
    {
        for (int i = 0; i < 9; i++)
        {
            if (tileImages[i] == null ||
                tileButtons[i] == null)
                continue;

            tileImages[i].sprite =
                GetSprite(i, powered[i]);

            tileImages[i].rectTransform.localRotation =
                Quaternion.Euler(
                    0,
                    0,
                    -90f * rotations[i]
                );

            tileButtons[i].interactable =
                isPlaying && !hasEnded &&
                i != 0 && i != 8;
        }
    }

    private Sprite GetSprite(int index, bool active)
    {
        switch (types[index])
        {
            case TileType.Sun:
                return active ? sunOn : sunOff;

            case TileType.Straight:
                return active ? straightOn : straightOff;

            case TileType.Corner:
                return active ? cornerOn : cornerOff;

            case TileType.Target:
                return active ? targetOn : targetOff;
        }

        return null;
    }

    private void GenerateGrid()
    {
        if (puzzleGrid == null)
        {
            Debug.LogError("Puzzle Grid is missing!");
            return;
        }

        for (int i = 0; i < 9; i++)
        {
            int index = i;

            GameObject tile = new GameObject(
                "Tile" + i,
                typeof(RectTransform),
                typeof(Image),
                typeof(Button)
            );

            tile.transform.SetParent(puzzleGrid, false);

            Image image = tile.GetComponent<Image>();
            image.sprite = GetSprite(i, false);
            image.preserveAspect = true;

            Button button = tile.GetComponent<Button>();

            button.targetGraphic = image;
            button.transition = Selectable.Transition.None;

            tileImages[i] = image;
            tileButtons[i] = button;

            button.onClick.AddListener(
                () => RotateTile(index)
            );
        }
    }

    // =====================================
    // CHECK SOLUTION
    // =====================================

    public void CheckSolution()
    {
        if (!isPlaying || IsSolved || hasEnded)
            return;

        bool allPowered = true;

        for (int i = 0; i < 9; i++)
        {
            if (!powered[i])
            {
                allPowered = false;
                break;
            }
        }

        if (allPowered)
        {
            StartCoroutine(SolvePuzzle());
        }
        else
        {
            WrongAttempt();
        }
    }

    private void WrongAttempt()
    {
        SetResult("Wrong connection! Try again!");

        // FIRST WRONG CHECK = PHARAOH CURSE

        RecordFirstAttempt(false);

        // Timer continues running.

        onWrongAttempt?.Invoke();

        Debug.Log("Wrong puzzle connection!");
    }

    // =====================================
    // SUCCESS
    // =====================================

    private IEnumerator SolvePuzzle()
    {
        if (IsSolved || hasEnded)
            yield break;

        // RECORD SUCCESS ONLY IF NO ATTEMPT WAS RECORDED

        RecordFirstAttempt(true);

        // STOP TIMER IMMEDIATELY

        IsSolved = true;
        isPlaying = false;
        hasEnded = true;

        UpdateVisuals();

        SetResult("The treasure is unlocked!");

        Debug.Log("PUZZLE SOLVED! TIMER STOPPED!");

        yield return new WaitForSecondsRealtime(0.3f);

        // START TREASURE SUCCESS SEQUENCE

        if (treasurePuzzleFlow != null)
        {
            Debug.Log("STARTING TREASURE VICTORY SEQUENCE!");

            treasurePuzzleFlow.OnPuzzleSolved();
        }
        else
        {
            Debug.LogError(
                "TreasurePuzzleFlow is NOT assigned in EgyptEnergyPuzzle!"
            );
        }

        // PRESERVE UNITY EVENT LISTENERS

        onPuzzleSolved?.Invoke();
    }

    // =====================================
    // UI
    // =====================================

    private void UpdateTimer()
    {
        if (timerText == null)
            return;

        timerText.text = timeLimit > 0
            ? Mathf.CeilToInt(timeLeft) + "s"
            : "";
    }

    private void SetResult(string message)
    {
        if (resultText != null)
            resultText.text = message;
    }
}

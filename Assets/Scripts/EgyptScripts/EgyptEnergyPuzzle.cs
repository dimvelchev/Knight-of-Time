
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Events;
using TMPro;
using System.Collections;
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
    [SerializeField] private EgyptDoorController treasureDoor;
    [SerializeField] private Collider2D doorCollider;
    [SerializeField] private float doorOpeningDuration = 1.5f;
    [SerializeField] private float timeLimit = 60f;

    [Header("Butterfly Effect")]
    [SerializeField] private UnityEvent onWrongAttempt;
    [SerializeField] private UnityEvent onPuzzleSolved;

    public bool ElixirBroken { get; private set; }
    public bool IsSolved { get; private set; }

    private bool isPlaying;
    private float timeLeft;

    private enum TileType
    {
        Sun,
        Straight,
        Corner,
        Target
    }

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

    // 0 = Up, 1 = Right, 2 = Down, 3 = Left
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

    private void Start()
    {
        GenerateGrid();

        if (unlockButton != null)
            unlockButton.onClick.AddListener(CheckSolution);

        if (puzzlePanel != null)
            puzzlePanel.SetActive(false);
    }

    private void Update()
    {
        if (!isPlaying || IsSolved || timeLimit <= 0)
            return;

        timeLeft -= Time.unscaledDeltaTime;
        timeLeft = Mathf.Max(0, timeLeft);

        UpdateTimer();

        if (timeLeft <= 0)
            WrongAttempt(true);
    }

    private void GenerateGrid()
    {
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
            button.transition =
                Selectable.Transition.None;

            tileImages[i] = image;
            tileButtons[i] = button;

            button.onClick.AddListener(
                () => RotateTile(index)
            );
        }
    }

    [ContextMenu("Open Puzzle")]
    public void OpenPuzzle()
    {
        if (!Application.isPlaying || IsSolved || isPlaying)
            return;

        puzzlePanel.SetActive(true);

        if (knight != null)
        {
            knight.CanControl = false;

            Rigidbody2D rb =
                knight.GetComponent<Rigidbody2D>();

            if (rb != null)
                rb.linearVelocity = Vector2.zero;
        }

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
    }

    private void RotateTile(int index)
    {
        if (!isPlaying || IsSolved)
            return;

        if (index == 0 || index == 8)
            return;

        rotations[index] =
            (rotations[index] + 1) % 4;

        SetResult("");
        UpdateEnergy();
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

    private void UpdateEnergy()
    {
        System.Array.Clear(powered, 0, powered.Length);

        Queue<int> queue = new Queue<int>();

        powered[0] = true;
        queue.Enqueue(0);

        while (queue.Count > 0)
        {
            int current = queue.Dequeue();

            // The final tile receives energy
            // but does not distribute it.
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

                int opposite = (direction + 2) % 4;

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

    private void UpdateVisuals()
    {
        for (int i = 0; i < 9; i++)
        {
            tileImages[i].sprite =
                GetSprite(i, powered[i]);

            tileImages[i].rectTransform.localRotation =
                Quaternion.Euler(
                    0, 0, -90f * rotations[i]
                );

            tileButtons[i].interactable =
                isPlaying && i != 0 && i != 8;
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

    public void CheckSolution()
    {
        if (!isPlaying || IsSolved)
            return;

        // All nine tiles must receive energy.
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
            WrongAttempt(false);
        }
    }

    private void WrongAttempt(bool timeout)
    {
        ElixirBroken = true;

        SetResult(timeout
            ? "Time is up! The elixir has shattered!"
            : "Wrong connection! The elixir has shattered!");

        if (timeLimit > 0)
            timeLeft = timeLimit;

        UpdateTimer();

        onWrongAttempt?.Invoke();
    }

    private IEnumerator SolvePuzzle()
    {
        IsSolved = true;
        isPlaying = false;

        UpdateVisuals();
        SetResult("The treasure is unlocked!");

        yield return new WaitForSecondsRealtime(0.8f);

        puzzlePanel.SetActive(false);

        if (treasureDoor != null)
            treasureDoor.OpenDoor();

        yield return new WaitForSecondsRealtime(
            doorOpeningDuration
        );

        if (doorCollider != null)
            doorCollider.enabled = false;

        if (knight != null)
            knight.CanControl = true;

        onPuzzleSolved?.Invoke();
    }

    private void UpdateTimer()
    {
        if (timerText != null)
        {
            timerText.text = timeLimit > 0
                ? Mathf.CeilToInt(timeLeft) + "s"
                : "";
        }
    }

    private void SetResult(string message)
    {
        if (resultText != null)
            resultText.text = message;
    }
}

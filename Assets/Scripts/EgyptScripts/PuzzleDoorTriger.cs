
using UnityEngine;

public class PuzzleDoorTrigger : MonoBehaviour
{
    [Header("Puzzle UI")]
    [SerializeField] private GameObject puzzlePanel;

    private KnightController currentKnight;
    private bool puzzleOpened = false;

    private void Start()
    {
        if (puzzlePanel != null)
            puzzlePanel.SetActive(false);
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (puzzleOpened)
            return;

        KnightController knight =
            other.GetComponentInParent<KnightController>();

        if (knight == null)
            return;

        currentKnight = knight;

        OpenPuzzle();
    }

    private void OpenPuzzle()
    {
        if (puzzlePanel == null)
        {
            Debug.LogError("Puzzle Panel is not assigned!");
            return;
        }

        puzzleOpened = true;

        if (currentKnight != null)
            currentKnight.CanControl = false;

        puzzlePanel.SetActive(true);

        Debug.Log("TREASURE PUZZLE OPENED!");
    }

    public void ClosePuzzle()
    {
        if (puzzlePanel != null)
            puzzlePanel.SetActive(false);

        if (currentKnight != null)
            currentKnight.CanControl = true;

        puzzleOpened = false;
        currentKnight = null;
    }
}

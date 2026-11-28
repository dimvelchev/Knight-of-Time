
using UnityEngine;
using UnityEngine.Events;

[RequireComponent(typeof(Collider2D))]
public class TreasureInteraction : MonoBehaviour, IInteractable
{
    [Header("Puzzle")]
    [SerializeField] private GameObject puzzlePanel;

    [Header("Events")]
    [SerializeField] private UnityEvent onPuzzleOpened;

    private KnightController currentKnight;
    private bool isOpened;

    public void Interact(KnightController knight)
    {
        if (knight == null || isOpened)
            return;

        if (puzzlePanel == null)
        {
            Debug.LogError("Puzzle Panel is not assigned!");
            return;
        }

        currentKnight = knight;
        isOpened = true;

        // Спираме движението на рицаря
        knight.CanControl = false;

        // Отваряме пъзела
        puzzlePanel.SetActive(true);

        onPuzzleOpened?.Invoke();

        Debug.Log("Treasure puzzle opened!");
    }

    public void ClosePuzzle()
    {
        if (puzzlePanel != null)
            puzzlePanel.SetActive(false);

        // Връщаме контрола на рицаря
        if (currentKnight != null)
            currentKnight.CanControl = true;

        currentKnight = null;
        isOpened = false;

        Debug.Log("Treasure puzzle closed!");
    }
}

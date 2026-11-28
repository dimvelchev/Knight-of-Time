
using UnityEngine;

[RequireComponent(typeof(Collider2D))]
public class PuzzleDoorTrigger : MonoBehaviour
{
    [Header("Puzzle Manager")]
    [SerializeField] private EgyptEnergyPuzzle puzzleManager;

    private void Awake()
    {
        if (puzzleManager == null)
        {
            puzzleManager =
                FindFirstObjectByType<EgyptEnergyPuzzle>();
        }
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        // Detect the Knight
        KnightController knight =
            other.GetComponent<KnightController>();

        if (knight == null)
        {
            knight =
                other.GetComponentInParent<KnightController>();
        }

        if (knight == null)
            return;

        if (puzzleManager == null)
        {
            Debug.LogError(
                "EgyptEnergyPuzzle is missing!"
            );
            return;
        }

        Debug.Log("KNIGHT ENTERED TREASURE PUZZLE!");

        // Start the actual puzzle
        puzzleManager.OpenPuzzle();
    }
}

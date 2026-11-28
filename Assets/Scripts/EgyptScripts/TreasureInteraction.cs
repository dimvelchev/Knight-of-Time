
using UnityEngine;

[RequireComponent(typeof(Collider2D))]
public class TreasureInteraction : MonoBehaviour, IInteractable
{
    [Header("Puzzle")]
    [SerializeField] private EgyptEnergyPuzzle puzzle;

    public void Interact(KnightController knight)
    {
        if (puzzle == null)
        {
            Debug.LogError("EgyptEnergyPuzzle is not assigned!");
            return;
        }

        puzzle.OpenPuzzle();

        Debug.Log("Treasure puzzle interaction started!");
    }
}

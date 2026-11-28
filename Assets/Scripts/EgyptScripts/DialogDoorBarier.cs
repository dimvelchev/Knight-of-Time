
using UnityEngine;

public class DialogueDoorBarrier : MonoBehaviour
{
    [Header("Door Barriers")]
    [SerializeField] private Collider2D[] barriers;

    private void Awake()
    {
        // Keep both entrances blocked at level start.
        SetBarriers(true);
    }

    public void UnlockBarriers()
    {
        // Remove the physical barriers.
        SetBarriers(false);

        Debug.Log("The Pharaoh's doors are now unlocked!");
    }

    private void SetBarriers(bool state)
    {
        foreach (Collider2D barrier in barriers)
        {
            if (barrier != null)
            {
                barrier.enabled = state;
            }
        }
    }
}

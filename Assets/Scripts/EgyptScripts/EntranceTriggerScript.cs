
using UnityEngine;

[RequireComponent(typeof(BoxCollider2D))]
public class EgyptEntranceTrigger : MonoBehaviour
{
    public enum DoorSide
    {
        Top,
        Bottom
    }

    [SerializeField] private DoorSide doorSide;

    [SerializeField]
    private EgyptEntranceManager entranceManager;

    private void Reset()
    {
        GetComponent<BoxCollider2D>().isTrigger = true;
    }

    private void OnTriggerStay2D(Collider2D other)
    {
        KnightController knight =
            other.GetComponentInParent<KnightController>();

        if (knight == null)
            return;

        if (entranceManager == null)
            return;

        if (doorSide == DoorSide.Top)
        {
            entranceManager.EnterTopDoor();
        }
        else
        {
            entranceManager.EnterBottomDoor();
        }
    }
}

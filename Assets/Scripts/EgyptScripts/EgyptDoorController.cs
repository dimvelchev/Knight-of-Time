
using UnityEngine;
using System.Collections;

public class EgyptDoorController : MonoBehaviour
{
    [SerializeField] private float openingDuration = 1f;

    private RectTransform door;
    private Vector2 closedPosition;
    private bool isOpen = false;

    private void Awake()
    {
        door = GetComponent<RectTransform>();
        closedPosition = door.anchoredPosition;
    }

    [ContextMenu("Open Door")]
    public void OpenDoor()
    {
        if (isOpen)
            return;

        isOpen = true;

        // Play door opening sound
        if (EgyptSoundManager.Instance != null)
        {
            EgyptSoundManager.Instance.PlayDoorOpen();
        }

        StartCoroutine(OpenAnimation());
    }

    private IEnumerator OpenAnimation()
    {
        Vector2 startPosition = door.anchoredPosition;

        Vector2 targetPosition = closedPosition +
            Vector2.up * door.rect.height;

        float elapsedTime = 0f;

        while (elapsedTime < openingDuration)
        {
            elapsedTime += Time.deltaTime;

            float progress = Mathf.Clamp01(
                elapsedTime / openingDuration);

            progress = Mathf.SmoothStep(0f, 1f, progress);

            door.anchoredPosition = Vector2.Lerp(
                startPosition, targetPosition, progress);

            yield return null;
        }

        door.anchoredPosition = targetPosition;
    }
}

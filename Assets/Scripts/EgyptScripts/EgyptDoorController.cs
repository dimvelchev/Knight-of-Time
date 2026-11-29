
using UnityEngine;
using System.Collections;

[RequireComponent(typeof(AudioSource))]
public class EgyptDoorController : MonoBehaviour
{
    [Header("Door Animation")]
    [SerializeField] private float openingDuration = 1f;

    [Header("Door Sound")]
    [SerializeField] private AudioClip doorOpenSound;

    [Range(0f, 1f)]
    [SerializeField] private float soundVolume = 1f;

    private RectTransform door;
    private AudioSource audioSource;

    private Vector2 closedPosition;
    private bool isOpen = false;

    private void Awake()
    {
        door = GetComponent<RectTransform>();
        audioSource = GetComponent<AudioSource>();

        closedPosition = door.anchoredPosition;

        audioSource.playOnAwake = false;
        audioSource.loop = false;
        audioSource.spatialBlend = 0f;
    }

    [ContextMenu("Open Door")]
    public void OpenDoor()
    {
        if (isOpen)
            return;

        isOpen = true;

        if (doorOpenSound != null)
        {
            audioSource.PlayOneShot(
                doorOpenSound,
                soundVolume
            );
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
                elapsedTime / openingDuration
            );

            progress = Mathf.SmoothStep(0f, 1f, progress);

            door.anchoredPosition = Vector2.Lerp(
                startPosition,
                targetPosition,
                progress
            );

            yield return null;
        }

        door.anchoredPosition = targetPosition;
    }
}


using UnityEngine;

[RequireComponent(typeof(AudioSource))]
public class EgyptSoundManager : MonoBehaviour
{
    public static EgyptSoundManager Instance { get; private set; }

    [Header("Sound Effects")]
    [SerializeField] private AudioClip doorOpenSound;
    [SerializeField] private AudioClip itemGainSound;

    [Header("Volume")]
    [Range(0f, 1f)]
    [SerializeField] private float doorVolume = 0.8f;

    [Range(0f, 1f)]
    [SerializeField] private float itemVolume = 0.8f;

    private AudioSource audioSource;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;

        audioSource = GetComponent<AudioSource>();

        audioSource.playOnAwake = false;
        audioSource.loop = false;
        audioSource.spatialBlend = 0f;
    }

    public void PlayDoorOpen()
    {
        if (doorOpenSound == null)
            return;

        audioSource.PlayOneShot(
            doorOpenSound,
            doorVolume
        );
    }

    public void PlayItemGain()
    {
        if (itemGainSound == null)
            return;

        audioSource.PlayOneShot(
            itemGainSound,
            itemVolume
        );
    }

    private void OnDestroy()
    {
        if (Instance == this)
            Instance = null;
    }
}


using UnityEngine;

public class EgyptSoundManager : MonoBehaviour
{
    public static EgyptSoundManager Instance { get; private set; }

    [Header("Audio Source")]
    [SerializeField] private AudioSource sfxSource;

    [Header("Egypt Sounds")]
    [SerializeField] private AudioClip itemGainSound;
    [SerializeField] private AudioClip doorOpenSound;

    [Header("Volume")]
    [Range(0f, 1f)]
    [SerializeField] private float sfxVolume = 1f;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;

        if (sfxSource == null)
            sfxSource = GetComponent<AudioSource>();
    }

    public void PlayItemGain()
    {
        PlaySound(itemGainSound);
    }

    public void PlayDoorOpen()
    {
        PlaySound(doorOpenSound);
    }

    private void PlaySound(AudioClip clip)
    {
        if (clip == null)
        {
            Debug.LogWarning("EgyptSoundManager: AudioClip is missing!");
            return;
        }

        if (sfxSource == null)
        {
            Debug.LogWarning("EgyptSoundManager: AudioSource is missing!");
            return;
        }

        sfxSource.PlayOneShot(clip, sfxVolume);
    }

    private void OnDestroy()
    {
        if (Instance == this)
            Instance = null;
    }
}


using UnityEngine;

public class GameAudioManager : MonoBehaviour
{
    public static GameAudioManager Instance { get; private set; }

    [Header("Audio Sources")]
    [SerializeField] private AudioSource sfxSource;
    [SerializeField] private AudioSource musicSource;

    [Header("Combat Sounds")]
    [SerializeField] private AudioClip hitSound;
    [SerializeField] private AudioClip missSound;
    [SerializeField] private AudioClip vikingGrunt;
    [SerializeField] private AudioClip knightGrunt;

    [Header("Music")]
    [SerializeField] private AudioClip vikingsMusic;

    [Header("Volumes")]
    [Range(0f, 1f)]
    [SerializeField] private float sfxVolume = 0.8f;

    [Range(0f, 1f)]
    [SerializeField] private float musicVolume = 0.35f;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);

        if (sfxSource == null)
            sfxSource = gameObject.AddComponent<AudioSource>();

        if (musicSource == null)
            musicSource = gameObject.AddComponent<AudioSource>();

        sfxSource.playOnAwake = false;
        sfxSource.loop = false;
        sfxSource.spatialBlend = 0f;

        musicSource.playOnAwake = false;
        musicSource.loop = true;
        musicSource.spatialBlend = 0f;
        musicSource.volume = musicVolume;
    }

    // KNIGHT ATTACK

    public void PlayHit()
    {
        PlaySFX(hitSound);
    }

    public void PlayMiss()
    {
        PlaySFX(missSound);
    }

    // DAMAGE SOUNDS

    public void PlayVikingGrunt()
    {
        PlaySFX(vikingGrunt);
    }

    public void PlayKnightGrunt()
    {
        PlaySFX(knightGrunt);
    }

    // GENERAL SFX

    private void PlaySFX(AudioClip clip)
    {
        if (clip == null || sfxSource == null)
            return;

        sfxSource.PlayOneShot(clip, sfxVolume);
    }

    // VIKING MUSIC

    public void PlayVikingsMusic()
    {
        if (vikingsMusic == null || musicSource == null)
            return;

        if (musicSource.clip == vikingsMusic &&
            musicSource.isPlaying)
            return;

        musicSource.Stop();
        musicSource.clip = vikingsMusic;
        musicSource.volume = musicVolume;
        musicSource.loop = true;
        musicSource.Play();

        Debug.Log("VIKINGS MUSIC STARTED!");
    }

    public void StopMusic()
    {
        if (musicSource != null)
            musicSource.Stop();
    }

    public void SetMusicVolume(float volume)
    {
        musicVolume = Mathf.Clamp01(volume);

        if (musicSource != null)
            musicSource.volume = musicVolume;
    }

    public void SetSFXVolume(float volume)
    {
        sfxVolume = Mathf.Clamp01(volume);
    }
}

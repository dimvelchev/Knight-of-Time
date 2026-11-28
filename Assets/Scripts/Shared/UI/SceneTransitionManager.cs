
using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class SceneTransitionManager : MonoBehaviour
{
    public static SceneTransitionManager Instance { get; private set; }

    [Header("Fade Settings")]
    [SerializeField] private CanvasGroup fadeGroup;
    [SerializeField] private float fadeDuration = 1f;

    [Header("Main Menu Music")]
    [SerializeField] private AudioSource mainMenuMusic;

    [Header("Egypt Music")]
    [SerializeField] private string egyptMusicObjectName = "EgyptMusic";

    private bool isTransitioning;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);

        fadeGroup.alpha = 0f;
        fadeGroup.interactable = false;
        fadeGroup.blocksRaycasts = false;
    }

    public void LoadEgyptLevel()
    {
        if (isTransitioning)
            return;

        Time.timeScale = 1f;

        StartCoroutine(TransitionToEgypt());
    }

    private IEnumerator TransitionToEgypt()
    {
        isTransitioning = true;

        fadeGroup.blocksRaycasts = true;

        float startVolume = mainMenuMusic != null
            ? mainMenuMusic.volume
            : 0f;

        float elapsed = 0f;

        // FADE OUT MAIN MENU AND MUSIC
        while (elapsed < fadeDuration)
        {
            elapsed += Time.unscaledDeltaTime;

            float t = Mathf.Clamp01(elapsed / fadeDuration);
            t = Mathf.SmoothStep(0f, 1f, t);

            fadeGroup.alpha = Mathf.Lerp(0f, 1f, t);

            if (mainMenuMusic != null)
            {
                mainMenuMusic.volume = Mathf.Lerp(
                    startVolume, 0f, t
                );
            }

            yield return null;
        }

        fadeGroup.alpha = 1f;

        if (mainMenuMusic != null)
        {
            mainMenuMusic.Stop();
        }

        // LOAD EGYPT LEVEL
        AsyncOperation operation =
            SceneManager.LoadSceneAsync("EgyptLevel");

        while (!operation.isDone)
        {
            yield return null;
        }

        yield return null;

        // FIND EGYPT MUSIC
        AudioSource egyptMusic = null;

        GameObject musicObject =
            GameObject.Find(egyptMusicObjectName);

        if (musicObject != null)
        {
            egyptMusic = musicObject.GetComponent<AudioSource>();
        }

        // START EGYPT MUSIC FROM ZERO VOLUME
        float egyptTargetVolume = 0f;

        if (egyptMusic != null)
        {
            egyptTargetVolume = egyptMusic.volume;

            egyptMusic.volume = 0f;
            egyptMusic.Play();
        }
        else
        {
            Debug.LogWarning(
                "EgyptMusic AudioSource was not found!"
            );
        }

        // FADE IN EGYPT LEVEL AND MUSIC
        elapsed = 0f;

        while (elapsed < fadeDuration)
        {
            elapsed += Time.unscaledDeltaTime;

            float t = Mathf.Clamp01(elapsed / fadeDuration);
            t = Mathf.SmoothStep(0f, 1f, t);

            fadeGroup.alpha = Mathf.Lerp(1f, 0f, t);

            if (egyptMusic != null)
            {
                egyptMusic.volume = Mathf.Lerp(
                    0f, egyptTargetVolume, t
                );
            }

            yield return null;
        }

        fadeGroup.alpha = 0f;

        if (egyptMusic != null)
        {
            egyptMusic.volume = egyptTargetVolume;
        }

        fadeGroup.blocksRaycasts = false;

        isTransitioning = false;
    }
}

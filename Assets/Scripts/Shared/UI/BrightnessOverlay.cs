using UnityEngine;
using UnityEngine.UI;

public class BrightnessOverlay : MonoBehaviour
{
    public static BrightnessOverlay Instance { get; private set; }

    [Header("Brightness Settings")]
    [Range(0f, 0.95f)]
    [SerializeField] private float maxDarkness = 0.65f;

    [SerializeField] private Image overlayImage;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);

        overlayImage.raycastTarget = false;

        ApplyBrightness(GameSettings.Brightness);
    }

    private void Update()
    {
        ApplyBrightness(GameSettings.Brightness);
    }

    public void ApplyBrightness(float brightness)
    {
        float normalized = Mathf.Clamp01(brightness / 100f);

        float darkness = (1f - normalized) * maxDarkness;

        overlayImage.color = new Color(0f, 0f, 0f, darkness);
    }

    private void OnDestroy()
    {
        if (Instance == this)
            Instance = null;
    }
}
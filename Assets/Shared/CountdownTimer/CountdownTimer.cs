using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Events;

public class CountdownTimer : MonoBehaviour
{
    [SerializeField, Min(0)] private float durationSeconds = 120f;
    [SerializeField] private bool autoStart = true;
    [SerializeField, Min(0)] private float warningSeconds = 10f;
    [SerializeField] private Color warningColor = new Color(1f, 0.35f, 0.35f);
    [SerializeField] private Image[] digitImages;
    [SerializeField] private Sprite[] digitSprites;
    [SerializeField] private UnityEvent onTimeExpired = new UnityEvent();

    public float RemainingSeconds { get; private set; }
    public bool IsRunning { get; private set; }
    public UnityEvent OnTimeExpired => onTimeExpired;
    private int lastDisplayed = -1;
    private bool expired;
    private bool initialized;

    private void Awake()
    {
        if (!initialized) ResetCountdown();
    }

    private void Start()
    {
        if (autoStart && !initialized) StartCountdown();
    }

    private void Update()
    {
        if (!IsRunning) return;
        RemainingSeconds = Mathf.Max(0f, RemainingSeconds - Time.deltaTime);
        RefreshDisplay();
        if (RemainingSeconds <= 0f) Finish();
    }

    public void StartCountdown() => StartCountdown(durationSeconds);

    public void StartCountdown(float seconds)
    {
        initialized = true;
        expired = false;
        RemainingSeconds = Mathf.Clamp(seconds, 0f, 5999f);
        IsRunning = RemainingSeconds > 0f;
        lastDisplayed = -1;
        RefreshDisplay();
        if (!IsRunning) Finish();
    }

    public void StopCountdown()
    {
        initialized = true;
        IsRunning = false;
    }

    public void ResumeCountdown()
    {
        if (!expired && RemainingSeconds > 0f) IsRunning = true;
    }

    public void ResetCountdown()
    {
        IsRunning = false;
        expired = false;
        RemainingSeconds = Mathf.Clamp(durationSeconds, 0f, 5999f);
        lastDisplayed = -1;
        RefreshDisplay();
    }

    private void Finish()
    {
        IsRunning = false;
        if (expired) return;
        expired = true;
        onTimeExpired.Invoke();
    }

    private void RefreshDisplay()
    {
        int seconds = Mathf.CeilToInt(RemainingSeconds);
        if (seconds == lastDisplayed) return;
        lastDisplayed = seconds;
        if (digitImages == null || digitImages.Length < 5 || digitSprites == null || digitSprites.Length < 11) return;
        int minutes = seconds / 60;
        int secs = seconds % 60;
        SetDigit(0, minutes / 10);
        SetDigit(1, minutes % 10);
        SetDigit(2, 10);
        SetDigit(3, secs / 10);
        SetDigit(4, secs % 10);
        Color tint = RemainingSeconds <= warningSeconds ? warningColor : Color.white;
        foreach (Image image in digitImages) if (image != null) image.color = tint;
    }

    private void SetDigit(int position, int value)
    {
        if (digitImages[position] != null) digitImages[position].sprite = digitSprites[value];
    }
}

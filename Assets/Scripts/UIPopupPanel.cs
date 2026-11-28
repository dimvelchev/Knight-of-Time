
using System.Collections;
using UnityEngine;

[RequireComponent(typeof(RectTransform))]
[RequireComponent(typeof(CanvasGroup))]
public class UIPopupPanel : MonoBehaviour
{
    [Header("Animation")]
    [SerializeField] private float animationDuration = 0.3f;
    [SerializeField] private float startScale = 0.7f;
    [SerializeField] private float overshootScale = 1.08f;

    [Header("Settings")]
    [SerializeField] private bool startHidden = true;

    private RectTransform rect;
    private CanvasGroup canvasGroup;
    private Vector3 originalScale;

    private Coroutine animationCoroutine;
    private bool isVisible;

    private void Awake()
    {
        rect = GetComponent<RectTransform>();
        canvasGroup = GetComponent<CanvasGroup>();

        originalScale = rect.localScale;

        if (startHidden)
            SetVisibleInstant(false);
        else
            SetVisibleInstant(true);
    }

    public void Show()
    {
        if (animationCoroutine != null)
            StopCoroutine(animationCoroutine);

        gameObject.SetActive(true);

        animationCoroutine =
            StartCoroutine(ShowAnimation());
    }

    public void Hide()
    {
        if (animationCoroutine != null)
            StopCoroutine(animationCoroutine);

        animationCoroutine =
            StartCoroutine(HideAnimation());
    }

    public void Toggle()
    {
        if (isVisible)
            Hide();
        else
            Show();
    }

    private IEnumerator ShowAnimation()
    {
        isVisible = true;

        canvasGroup.interactable = true;
        canvasGroup.blocksRaycasts = true;

        rect.localScale = originalScale * startScale;
        canvasGroup.alpha = 0f;

        float elapsed = 0f;

        while (elapsed < animationDuration)
        {
            elapsed += Time.unscaledDeltaTime;

            float progress = Mathf.Clamp01(
                elapsed / animationDuration
            );

            canvasGroup.alpha = progress;

            float scale;

            if (progress < 0.7f)
            {
                float t = progress / 0.7f;

                scale = Mathf.Lerp(
                    startScale,
                    overshootScale,
                    Mathf.SmoothStep(0f, 1f, t)
                );
            }
            else
            {
                float t = (progress - 0.7f) / 0.3f;

                scale = Mathf.Lerp(
                    overshootScale,
                    1f,
                    Mathf.SmoothStep(0f, 1f, t)
                );
            }

            rect.localScale = originalScale * scale;

            yield return null;
        }

        rect.localScale = originalScale;
        canvasGroup.alpha = 1f;

        animationCoroutine = null;
    }

    private IEnumerator HideAnimation()
    {
        isVisible = false;

        canvasGroup.interactable = false;
        canvasGroup.blocksRaycasts = false;

        float elapsed = 0f;
        Vector3 initialScale = rect.localScale;

        while (elapsed < animationDuration)
        {
            elapsed += Time.unscaledDeltaTime;

            float progress = Mathf.Clamp01(
                elapsed / animationDuration
            );

            float smooth = Mathf.SmoothStep(
                0f, 1f, progress
            );

            canvasGroup.alpha = 1f - smooth;

            rect.localScale = Vector3.Lerp(
                initialScale,
                originalScale * startScale,
                smooth
            );

            yield return null;
        }

        canvasGroup.alpha = 0f;
        rect.localScale = originalScale;

        animationCoroutine = null;
    }

    private void SetVisibleInstant(bool visible)
    {
        isVisible = visible;

        canvasGroup.alpha = visible ? 1f : 0f;

        canvasGroup.interactable = visible;
        canvasGroup.blocksRaycasts = visible;

        rect.localScale = originalScale;
    }
}


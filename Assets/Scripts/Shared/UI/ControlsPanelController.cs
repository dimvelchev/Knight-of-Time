using System.Collections;
using UnityEngine;

public class ControlsPanelController : MonoBehaviour
{
    [SerializeField] private CanvasGroup canvasGroup;
    [SerializeField] private RectTransform panelBackground;

    [SerializeField] private float openDuration = 0.25f;
    [SerializeField] private float closeDuration = 0.2f;
    [SerializeField] private float startScale = 0.75f;

    private Coroutine currentAnimation;

    public void OpenPanel()
    {
        gameObject.SetActive(true);

        if (currentAnimation != null)
            StopCoroutine(currentAnimation);

        canvasGroup.alpha = 0f;
        panelBackground.localScale = Vector3.one * startScale;

        currentAnimation = StartCoroutine(
            AnimatePanel(1f, 1f, openDuration, false)
        );
    }

    public void ClosePanel()
    {
        if (!gameObject.activeInHierarchy)
            return;

        if (currentAnimation != null)
            StopCoroutine(currentAnimation);

        currentAnimation = StartCoroutine(
            AnimatePanel(0f, startScale, closeDuration, true)
        );
    }

    private IEnumerator AnimatePanel(
        float targetAlpha,
        float targetScale,
        float duration,
        bool closing)
    {
        canvasGroup.interactable = false;
        canvasGroup.blocksRaycasts = true;

        float initialAlpha = canvasGroup.alpha;
        Vector3 initialScale = panelBackground.localScale;

        float elapsed = 0f;

        while (elapsed < duration)
        {
            elapsed += Time.unscaledDeltaTime;

            float t = Mathf.Clamp01(elapsed / duration);
            t = Mathf.SmoothStep(0f, 1f, t);

            canvasGroup.alpha = Mathf.Lerp(
                initialAlpha, targetAlpha, t
            );

            panelBackground.localScale = Vector3.Lerp(
                initialScale,
                Vector3.one * targetScale,
                t
            );

            yield return null;
        }

        canvasGroup.alpha = targetAlpha;
        panelBackground.localScale = Vector3.one * targetScale;

        canvasGroup.interactable = !closing;
        canvasGroup.blocksRaycasts = !closing;

        currentAnimation = null;

        if (closing)
            gameObject.SetActive(false);
    }
}
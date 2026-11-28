using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;

[RequireComponent(typeof(Button))]
public class UIButtonHoverEffect : MonoBehaviour,
    IPointerEnterHandler,
    IPointerExitHandler,
    IPointerDownHandler,
    IPointerUpHandler
{
    [SerializeField] private float hoverScale = 1.05f;
    [SerializeField] private float pressedScale = 0.95f;
    [SerializeField] private float animationSpeed = 15f;

    private Vector3 originalScale;
    private Vector3 targetScale;
    private Button button;

    private bool isHovered;

    private void Awake()
    {
        button = GetComponent<Button>();
        originalScale = transform.localScale;
        targetScale = originalScale;
    }

    private void Update()
    {
        if (!button.IsInteractable())
            targetScale = originalScale;

        transform.localScale = Vector3.Lerp(
            transform.localScale,
            targetScale,
            Time.unscaledDeltaTime * animationSpeed
        );
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        isHovered = true;

        if (button.IsInteractable())
            targetScale = originalScale * hoverScale;
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        isHovered = false;
        targetScale = originalScale;
    }

    public void OnPointerDown(PointerEventData eventData)
    {
        if (button.IsInteractable() &&
            eventData.button == PointerEventData.InputButton.Left)
        {
            targetScale = originalScale * pressedScale;
        }
    }

    public void OnPointerUp(PointerEventData eventData)
    {
        targetScale = isHovered && button.IsInteractable()
            ? originalScale * hoverScale
            : originalScale;
    }

    private void OnDisable()
    {
        isHovered = false;
        targetScale = originalScale;
        transform.localScale = originalScale;
    }
}
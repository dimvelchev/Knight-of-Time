
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;

public class UIButtonHover : MonoBehaviour,
    IPointerEnterHandler,
    IPointerExitHandler,
    IPointerDownHandler,
    IPointerUpHandler
{
    [Header("Hover Settings")]
    [SerializeField] private float hoverScale = 1.08f;
    [SerializeField] private float animationSpeed = 12f;

    [Header("Colors")]
    [SerializeField] private Color hoverColor =
        new Color(1f, 0.85f, 0.45f);

    [SerializeField] private Color pressedColor =
        new Color(0.85f, 0.7f, 0.35f);

    private RectTransform rect;
    private Graphic graphic;

    private Vector3 originalScale;
    private Color originalColor;

    private Vector3 targetScale;
    private Color targetColor;

    private bool isHovering;
    private bool isPressed;

    private void Awake()
    {
        rect = GetComponent<RectTransform>();
        graphic = GetComponent<Graphic>();

        if (graphic == null)
            graphic = GetComponentInChildren<Graphic>();

        originalScale = rect.localScale;
        targetScale = originalScale;

        if (graphic != null)
        {
            originalColor = graphic.color;
            targetColor = originalColor;
        }
    }

    private void Update()
    {
        rect.localScale = Vector3.Lerp(
            rect.localScale,
            targetScale,
            Time.unscaledDeltaTime * animationSpeed
        );

        if (graphic != null)
        {
            graphic.color = Color.Lerp(
                graphic.color,
                targetColor,
                Time.unscaledDeltaTime * animationSpeed
            );
        }
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        isHovering = true;

        UpdateTarget();
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        isHovering = false;
        isPressed = false;

        UpdateTarget();
    }

    public void OnPointerDown(PointerEventData eventData)
    {
        isPressed = true;

        UpdateTarget();
    }

    public void OnPointerUp(PointerEventData eventData)
    {
        isPressed = false;

        UpdateTarget();
    }

    private void UpdateTarget()
    {
        if (isPressed)
        {
            targetScale = originalScale * (hoverScale * 0.95f);

            if (graphic != null)
                targetColor = pressedColor;
        }
        else if (isHovering)
        {
            targetScale = originalScale * hoverScale;

            if (graphic != null)
                targetColor = hoverColor;
        }
        else
        {
            targetScale = originalScale;
            targetColor = originalColor;
        }
    }

    private void OnDisable()
    {
        if (rect != null)
            rect.localScale = originalScale;

        if (graphic != null)
            graphic.color = originalColor;

        isHovering = false;
        isPressed = false;

        targetScale = originalScale;
        targetColor = originalColor;
    }
}

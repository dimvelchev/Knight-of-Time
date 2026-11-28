
using UnityEngine;
using UnityEngine.UI;

public class UniversalHealthBar : MonoBehaviour
{
    [Header("UI References")]
    [SerializeField] private Image fill;
    [SerializeField] private Text healthText;

    [Header("Health")]
    [SerializeField, Min(1f)] private float maxHealth = 100f;
    [SerializeField] private float currentHealth = 100f;

    [Header("Items")]
    [SerializeField] private Image[] itemIcons = new Image[2];
    [SerializeField] private Text itemsLabel;

    public float MaxHealth => maxHealth;
    public float CurrentHealth => currentHealth;

    public int ItemSlotCount =>
        itemIcons == null ? 0 : Mathf.Min(2, itemIcons.Length);

    private void Awake()
    {
        EnsureFont(healthText);
        EnsureFont(itemsLabel);

        ConfigureFill();
        SetHealth(currentHealth, maxHealth);

        for (int i = 0; i < ItemSlotCount; i++)
        {
            if (itemIcons[i] != null)
                itemIcons[i].enabled = itemIcons[i].sprite != null;
        }
    }

    private static void EnsureFont(Text text)
    {
        if (text != null && text.font == null)
        {
            text.font =
                Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        }
    }

    private void ConfigureFill()
    {
        if (fill == null)
        {
            Debug.LogError(
                "HealthBar: Fill Image is not assigned!",
                this
            );
            return;
        }

        fill.type = Image.Type.Filled;
        fill.fillMethod = Image.FillMethod.Horizontal;
        fill.fillOrigin = (int)Image.OriginHorizontal.Left;
    }

    // UPDATE HEALTH

    public void SetHealth(float current, float maximum)
    {
        maxHealth = Mathf.Max(1f, maximum);

        currentHealth = Mathf.Clamp(
            current,
            0f,
            maxHealth
        );

        if (fill != null)
        {
            fill.fillAmount = currentHealth / maxHealth;
        }

        if (healthText != null)
        {
            healthText.text =
                $"{Mathf.CeilToInt(currentHealth)} / " +
                $"{Mathf.CeilToInt(maxHealth)}";
        }
    }

    public void SetHealth(float current)
    {
        SetHealth(current, maxHealth);
    }

    public void Bind(Image barFill, Text label)
    {
        fill = barFill;
        healthText = label;

        EnsureFont(healthText);
        ConfigureFill();

        SetHealth(currentHealth, maxHealth);
    }

    // ITEMS

    public void SetItem(int slotIndex, Sprite icon)
    {
        if (slotIndex < 0 ||
            slotIndex >= ItemSlotCount ||
            itemIcons[slotIndex] == null)
            return;

        itemIcons[slotIndex].sprite = icon;
        itemIcons[slotIndex].enabled = icon != null;
    }

    public void ClearItem(int slotIndex)
    {
        SetItem(slotIndex, null);
    }

    public void ClearItems()
    {
        for (int i = 0; i < ItemSlotCount; i++)
            ClearItem(i);
    }

    public void SetItems(params Sprite[] icons)
    {
        for (int i = 0; i < ItemSlotCount; i++)
        {
            SetItem(
                i,
                icons != null && i < icons.Length
                    ? icons[i]
                    : null
            );
        }
    }

    public void BindItems(Image[] icons, Text label)
    {
        itemIcons = icons;
        itemsLabel = label;

        EnsureFont(itemsLabel);
    }
}

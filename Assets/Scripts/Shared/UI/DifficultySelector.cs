
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;

public class DifficultySelector : MonoBehaviour
{
    [Header("Difficulty Buttons")]
    [SerializeField] private Button easyButton;
    [SerializeField] private Button mediumButton;
    [SerializeField] private Button hardButton;

    [Header("Button Sprites")]
    [SerializeField] private Sprite normalSprite;
    [SerializeField] private Sprite selectedSprite;

    private UISoundManager uiSoundManager;

    private EventTrigger.Entry easyHoverEntry;
    private EventTrigger.Entry mediumHoverEntry;
    private EventTrigger.Entry hardHoverEntry;

    public enum Difficulty
    {
        Easy = 0,
        Medium = 1,
        Hard = 2
    }

    public static Difficulty CurrentDifficulty =>
        (Difficulty)Mathf.Clamp(
            PlayerPrefs.GetInt("Difficulty", 1), 0, 2);

    private void Awake()
    {
        uiSoundManager = FindAnyObjectByType<UISoundManager>();

        easyButton.onClick.AddListener(SelectEasy);
        mediumButton.onClick.AddListener(SelectMedium);
        hardButton.onClick.AddListener(SelectHard);

        easyHoverEntry = AddHoverSound(easyButton);
        mediumHoverEntry = AddHoverSound(mediumButton);
        hardHoverEntry = AddHoverSound(hardButton);
    }

    private EventTrigger.Entry AddHoverSound(Button button)
    {
        EventTrigger trigger = button.GetComponent<EventTrigger>();

        if (trigger == null)
            trigger = button.gameObject.AddComponent<EventTrigger>();

        if (trigger.triggers == null)
            trigger.triggers = new System.Collections.Generic.List<EventTrigger.Entry>();

        EventTrigger.Entry entry = new EventTrigger.Entry();
        entry.eventID = EventTriggerType.PointerEnter;

        entry.callback.AddListener((eventData) =>
        {
            if (button.interactable)
                uiSoundManager?.PlayHover();
        });

        trigger.triggers.Add(entry);

        return entry;
    }

    private void OnEnable()
    {
        UpdateVisuals();
    }

    public void SelectEasy()
    {
        SetDifficulty(Difficulty.Easy);
    }

    public void SelectMedium()
    {
        SetDifficulty(Difficulty.Medium);
    }

    public void SelectHard()
    {
        SetDifficulty(Difficulty.Hard);
    }

    private void SetDifficulty(Difficulty difficulty)
    {
        if (CurrentDifficulty == difficulty)
            return;

        uiSoundManager?.PlayClick();

        PlayerPrefs.SetInt("Difficulty", (int)difficulty);
        PlayerPrefs.Save();

        UpdateVisuals();
    }

    private void UpdateVisuals()
    {
        UpdateButton(easyButton, Difficulty.Easy);
        UpdateButton(mediumButton, Difficulty.Medium);
        UpdateButton(hardButton, Difficulty.Hard);
    }

    private void UpdateButton(Button button, Difficulty difficulty)
    {
        bool isSelected = CurrentDifficulty == difficulty;

        button.image.sprite = isSelected
            ? selectedSprite
            : normalSprite;

        button.interactable = !isSelected;
    }

    private void OnDestroy()
    {
        easyButton.onClick.RemoveListener(SelectEasy);
        mediumButton.onClick.RemoveListener(SelectMedium);
        hardButton.onClick.RemoveListener(SelectHard);

        RemoveHoverSound(easyButton, easyHoverEntry);
        RemoveHoverSound(mediumButton, mediumHoverEntry);
        RemoveHoverSound(hardButton, hardHoverEntry);
    }

    private void RemoveHoverSound(Button button, EventTrigger.Entry entry)
    {
        if (button == null || entry == null)
            return;

        EventTrigger trigger = button.GetComponent<EventTrigger>();

        if (trigger != null && trigger.triggers != null)
            trigger.triggers.Remove(entry);
    }
}

using UnityEngine;
using UnityEngine.UI;

public class DifficultySelector : MonoBehaviour
{
    [Header("Difficulty Buttons")]
    [SerializeField] private Button easyButton;
    [SerializeField] private Button mediumButton;
    [SerializeField] private Button hardButton;

    [Header("Button Sprites")]
    [SerializeField] private Sprite normalSprite;
    [SerializeField] private Sprite selectedSprite;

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
        easyButton.onClick.AddListener(SelectEasy);
        mediumButton.onClick.AddListener(SelectMedium);
        hardButton.onClick.AddListener(SelectHard);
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
    }
}
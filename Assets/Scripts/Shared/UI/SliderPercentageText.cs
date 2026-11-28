using UnityEngine;
using UnityEngine.UI;
using TMPro;

[RequireComponent(typeof(Slider))]
public class SliderPercentageText : MonoBehaviour
{
    [SerializeField] private TMP_Text percentageText;

    private Slider slider;

    private void Awake()
    {
        slider = GetComponent<Slider>();
    }

    private void OnEnable()
    {
        slider.onValueChanged.AddListener(UpdatePercentage);
        UpdatePercentage(slider.value);
    }

    private void OnDisable()
    {
        slider.onValueChanged.RemoveListener(UpdatePercentage);
    }

    private void UpdatePercentage(float value)
    {
        percentageText.text = Mathf.RoundToInt(value) + "%";
    }
}
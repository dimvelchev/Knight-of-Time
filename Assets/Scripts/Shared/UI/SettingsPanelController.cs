using UnityEngine;
using UnityEngine.UI;

public class SettingsPanelController : MonoBehaviour
{
    [SerializeField] private Slider volumeSlider;
    [SerializeField] private Slider brightnessSlider;

    private void OnEnable()
    {
        volumeSlider.value = GameSettings.Volume;
        brightnessSlider.value = GameSettings.Brightness;

        volumeSlider.onValueChanged.AddListener(
            GameSettings.SetVolume);

        brightnessSlider.onValueChanged.AddListener(
            GameSettings.SetBrightness);
    }

    private void OnDisable()
    {
        volumeSlider.onValueChanged.RemoveListener(
            GameSettings.SetVolume);

        brightnessSlider.onValueChanged.RemoveListener(
            GameSettings.SetBrightness);
    }
}
using UnityEngine;

public static class GameSettings
{
    private const string VolumeKey = "Volume";
    private const string BrightnessKey = "Brightness";

    public static float Volume =>
        Mathf.Clamp(PlayerPrefs.GetFloat(VolumeKey, 100f), 0f, 100f);

    public static float Brightness =>
        Mathf.Clamp(PlayerPrefs.GetFloat(BrightnessKey, 100f), 0f, 100f);

    [RuntimeInitializeOnLoadMethod(
        RuntimeInitializeLoadType.BeforeSceneLoad)]
    private static void Initialize()
    {
        AudioListener.volume = Volume / 100f;
    }

    public static void SetVolume(float value)
    {
        value = Mathf.Clamp(value, 0f, 100f);

        AudioListener.volume = value / 100f;

        PlayerPrefs.SetFloat(VolumeKey, value);
        PlayerPrefs.Save();
    }

    public static void SetBrightness(float value)
    {
        value = Mathf.Clamp(value, 0f, 100f);

        PlayerPrefs.SetFloat(BrightnessKey, value);
        PlayerPrefs.Save();
    }
}
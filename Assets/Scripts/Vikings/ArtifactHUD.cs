
using UnityEngine;
using UnityEngine.UI;

public class ArtifactHUD : MonoBehaviour
{
    [Header("Artifact Icon")]
    [SerializeField] private Image artifactIcon;

    [Header("Artifact Sprites")]
    [SerializeField] private Sprite raAmuletSprite;
    [SerializeField] private Sprite horusEyeSprite;

    private void Start()
    {
        UpdateArtifactIcon();
    }

    public void UpdateArtifactIcon()
    {
        if (artifactIcon == null)
        {
            Debug.LogError("Artifact Icon is missing!");
            return;
        }

        if (GameProgressManager.Instance == null)
        {
            Debug.LogError("GameProgressManager not found!");
            artifactIcon.enabled = false;
            return;
        }

        switch (GameProgressManager.Instance.EgyptChoice)
        {
            case EgyptArtifactChoice.SunAmuletOfRa:

                artifactIcon.sprite = raAmuletSprite;
                artifactIcon.enabled = raAmuletSprite != null;
                Debug.Log("HUD: Amulet of Ra displayed!");
                break;

            case EgyptArtifactChoice.EyeOfHorus:

                artifactIcon.sprite = horusEyeSprite;
                artifactIcon.enabled = horusEyeSprite != null;
                Debug.Log("HUD: Eye of Horus displayed!");
                break;

            default:

                artifactIcon.enabled = false;
                Debug.Log("No artifact selected.");
                break;
        }

        artifactIcon.preserveAspect = true;
    }
}

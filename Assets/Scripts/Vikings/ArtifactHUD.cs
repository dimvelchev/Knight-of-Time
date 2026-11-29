
using UnityEngine;
using UnityEngine.UI;

public class ArtifactHUD : MonoBehaviour
{
    [Header("Artifact Slot")]
    [SerializeField] private Image artifactIcon;

    [Header("Artifact Sprites")]
    [SerializeField] private Sprite eyeOfHorusSprite;
    [SerializeField] private Sprite sunAmuletSprite;

    private void Start()
    {
        UpdateArtifactIcon();
    }

    public void UpdateArtifactIcon()
    {
        if (artifactIcon == null)
        {
            Debug.LogError("ArtifactHUD: ItemSlot_1 is missing!");
            return;
        }

        if (GameProgressManager.Instance == null)
        {
            Debug.LogError("ArtifactHUD: GameProgressManager not found!");
            artifactIcon.enabled = false;
            return;
        }

        EgyptArtifactChoice choice =
            GameProgressManager.Instance.EgyptChoice;

        switch (choice)
        {
            case EgyptArtifactChoice.EyeOfHorus:

                artifactIcon.sprite = eyeOfHorusSprite;
                artifactIcon.enabled = eyeOfHorusSprite != null;

                Debug.Log("HUD: Eye of Horus displayed!");
                break;

            case EgyptArtifactChoice.SunAmuletOfRa:

                artifactIcon.sprite = sunAmuletSprite;
                artifactIcon.enabled = sunAmuletSprite != null;

                Debug.Log("HUD: Sun Amulet of Ra displayed!");
                break;

            default:

                artifactIcon.enabled = false;
                Debug.Log("HUD: No artifact selected.");
                break;
        }

        artifactIcon.preserveAspect = true;
        artifactIcon.color = Color.white;
    }
}

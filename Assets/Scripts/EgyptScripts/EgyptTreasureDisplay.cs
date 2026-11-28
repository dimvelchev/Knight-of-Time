
using UnityEngine;
using UnityEngine.UI;

public class EgyptTreasureDisplay : MonoBehaviour
{
    [Header("Treasure Items")]
    [SerializeField] private Image elixirImage;
    [SerializeField] private Image artifactImage;

    [Header("Artifact Sprites")]
    [SerializeField] private Sprite sunAmuletOfRa;
    [SerializeField] private Sprite eyeOfHorus;

    private void Start()
    {
        ShowSelectedRewards();
    }

    public void ShowSelectedRewards()
    {
        if (elixirImage == null || artifactImage == null)
        {
            Debug.LogError("Treasure Images are not assigned!");
            return;
        }

        if (GameProgressManager.Instance == null)
        {
            Debug.LogError("GameProgressManager not found!");
            return;
        }

        elixirImage.enabled = true;

        switch (GameProgressManager.Instance.EgyptChoice)
        {
            case EgyptArtifactChoice.SunAmuletOfRa:

                artifactImage.sprite = sunAmuletOfRa;
                artifactImage.enabled = true;

                Debug.Log("Showing Sun Amulet of Ra!");
                break;

            case EgyptArtifactChoice.EyeOfHorus:

                artifactImage.sprite = eyeOfHorus;
                artifactImage.enabled = true;

                Debug.Log("Showing Eye of Horus!");
                break;

            default:

                artifactImage.enabled = false;

                Debug.LogWarning("No artifact choice saved!");
                break;
        }

        artifactImage.preserveAspect = true;
    }
}

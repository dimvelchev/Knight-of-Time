
using System.Collections;
using UnityEngine;
using TMPro;

public class PharaohAppearance : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private GameObject pharaohPrefab;
    [SerializeField] private PlayerHealth playerHealth;

    [Header("Settings")]
    [SerializeField] private int damageAmount = 35;
    [SerializeField] private float visibleDuration = 1f;
    [SerializeField] private Vector3 spawnOffset =
        new Vector3(0f, 1.2f, 0f);

    private bool activated;

    public void ShowPharaoh()
    {
        if (activated || pharaohPrefab == null ||
            playerHealth == null)
            return;

        StartCoroutine(PharaohSequence());
    }

    private IEnumerator PharaohSequence()
    {
        activated = true;

        // Spawn Pharaoh near Knight
        GameObject pharaoh = Instantiate(
            pharaohPrefab,
            playerHealth.transform.position + spawnOffset,
            Quaternion.identity
        );

        // Set speech text
        TMP_Text speech =
            pharaoh.GetComponentInChildren<TMP_Text>(true);

        if (speech != null)
            speech.text = "I told you!";

        // Remove exactly 35 HP
        playerHealth.TakeDamage(damageAmount);

        Debug.Log("Pharaoh appeared! Knight lost 35 HP.");

        // Stay visible for one second
        yield return new WaitForSecondsRealtime(visibleDuration);

        Destroy(pharaoh);
    }

    [ContextMenu("TEST PHARAOH")]
    private void TestPharaoh()
    {
        ShowPharaoh();
    }
}

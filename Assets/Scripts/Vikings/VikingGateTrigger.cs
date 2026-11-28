
using UnityEngine;

public class VikingGateTrigger : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private VikingsLevelManager levelManager;

    private bool captured;

    private void OnTriggerEnter2D(Collider2D other)
    {
        CheckEnemy(other);
    }

    private void OnTriggerStay2D(Collider2D other)
    {
        CheckEnemy(other);
    }

    private void CheckEnemy(Collider2D other)
    {
        if (captured || levelManager == null)
            return;

        if (!levelManager.IsPlaying)
            return;

        // Never allow the player to capture the village.
        KnightController player =
            other.GetComponentInParent<KnightController>();

        if (player != null)
            return;

        // Only Vikings can capture the village.
        VikingEnemyReady enemy =
            other.GetComponentInParent<VikingEnemyReady>();

        if (enemy == null)
            return;

        // Ignore disabled enemy colliders.
        Collider2D enemyCollider =
            enemy.GetComponent<Collider2D>();

        if (enemyCollider == null || !enemyCollider.enabled)
            return;

        captured = true;

        Debug.Log("VIKING REACHED GATE! VILLAGE CAPTURED!");

        levelManager.VillageCaptured();
    }
}

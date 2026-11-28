using UnityEngine;

public class VikingGateTrigger : MonoBehaviour
{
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

        VikingEnemyReady enemy =
            other.GetComponentInParent<VikingEnemyReady>();

        if (enemy == null)
            return;

        Collider2D enemyCollider =
            enemy.GetComponent<Collider2D>();

        if (enemyCollider == null || !enemyCollider.enabled)
            return;

        captured = true;

        Debug.Log("Village Captured!");

        levelManager.VillageCaptured();
    }
}
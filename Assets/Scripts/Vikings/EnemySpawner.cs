
using UnityEngine;

public class EnemySpawner : MonoBehaviour
{
    [Header("Enemy Settings")]
    [SerializeField] private GameObject enemyPrefab;
    [SerializeField] private Transform gateTarget;
    [SerializeField] private Transform playerTarget;

    [Header("Spawn Points")]
    [SerializeField] private Transform[] centerSpawnPoints;
    [SerializeField] private Transform[] sideSpawnPoints;

    [Header("Spawn Distribution")]
    [Range(0f, 1f)]
    [SerializeField] private float centerSpawnChance = 0.8f;

    [Header("Spawn Timing")]
    [SerializeField] private float firstSpawnDelay = 1.5f;
    [SerializeField] private float startInterval = 4f;
    [SerializeField] private float minInterval = 1.5f;
    [SerializeField] private float difficultyDuration = 120f;

    [Header("Revive Artifact")]
    [SerializeField] private bool hasReviveArtifact;

    private float elapsedTime;
    private float spawnTimer;
    private bool isSpawning;
    private bool firstSpawn = true;

    private void Update()
    {
        if (!isSpawning)
            return;

        elapsedTime += Time.deltaTime;
        spawnTimer += Time.deltaTime;

        float progress = Mathf.Clamp01(
            elapsedTime / Mathf.Max(difficultyDuration, 0.01f)
        );

        float currentInterval = Mathf.Lerp(
            startInterval,
            minInterval,
            progress
        );

        // Revive Artifact doubles spawn frequency.
        if (hasReviveArtifact)
        {
            currentInterval *= 0.5f;
        }

        float requiredTime = firstSpawn
            ? firstSpawnDelay
            : currentInterval;

        if (spawnTimer >= requiredTime)
        {
            SpawnEnemy();

            spawnTimer = 0f;
            firstSpawn = false;
        }
    }

    private void SpawnEnemy()
    {
        if (enemyPrefab == null ||
            gateTarget == null ||
            playerTarget == null)
        {
            Debug.LogWarning("EnemySpawner: Missing references!");
            return;
        }

        Transform spawnPoint = GetSpawnPoint();

        if (spawnPoint == null)
        {
            Debug.LogWarning("EnemySpawner: No spawn points assigned!");
            return;
        }

        GameObject enemy = Instantiate(
            enemyPrefab,
            spawnPoint.position,
            Quaternion.identity
        );

        // Use the new AI script.
        // Do NOT add VikingEnemyMovement!

        VikingEnemyReady enemyAI =
            enemy.GetComponent<VikingEnemyReady>();

        if (enemyAI == null)
        {
            enemyAI = enemy.GetComponentInChildren<VikingEnemyReady>();
        }

        if (enemyAI == null)
        {
            Debug.LogError(
                "Enemy prefab is missing VikingEnemyReady!"
            );

            Destroy(enemy);
            return;
        }

        enemyAI.SetTargets(gateTarget, playerTarget);

        Debug.Log("Viking spawned at: " + spawnPoint.name);
    }

    private Transform GetSpawnPoint()
    {
        bool useCenter = Random.value < centerSpawnChance;

        Transform[] selectedPoints = useCenter
            ? centerSpawnPoints
            : sideSpawnPoints;

        // Fallback to the other group if the selected group is empty.
        if (!HasValidPoints(selectedPoints))
        {
            selectedPoints = useCenter
                ? sideSpawnPoints
                : centerSpawnPoints;
        }

        if (HasValidPoints(selectedPoints))
        {
            return GetRandomValidPoint(selectedPoints);
        }

        return null;
    }

    private bool HasValidPoints(Transform[] points)
    {
        if (points == null)
            return false;

        foreach (Transform point in points)
        {
            if (point != null)
                return true;
        }

        return false;
    }

    private Transform GetRandomValidPoint(Transform[] points)
    {
        int attempts = points.Length * 2;

        for (int i = 0; i < attempts; i++)
        {
            Transform point = points[
                Random.Range(0, points.Length)
            ];

            if (point != null)
                return point;
        }

        return null;
    }

    public void SetReviveArtifactOwned(bool owned)
    {
        hasReviveArtifact = owned;

        Debug.Log(
            "Revive Artifact: " +
            (owned ? "ACTIVE" : "INACTIVE")
        );
    }

    public void StartSpawning()
    {
        elapsedTime = 0f;
        spawnTimer = 0f;
        firstSpawn = true;
        isSpawning = true;

        Debug.Log("Enemy Spawning Started!");
    }

    public void StopSpawning()
    {
        isSpawning = false;
    }
}

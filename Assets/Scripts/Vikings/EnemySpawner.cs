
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

    [Header("Artifact Settings")]
    [SerializeField] private bool hasSpawnRateArtifact;

    private EgyptArtifactChoice selectedArtifact;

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

        // Sun Amulet of Ra: twice as many enemies.
        if (hasSpawnRateArtifact)
            currentInterval *= 0.5f;

        float requiredTime = firstSpawn
            ? firstSpawnDelay
            : currentInterval;

        if (firstSpawn && hasSpawnRateArtifact)
            requiredTime *= 0.5f;

        if (spawnTimer >= requiredTime)
        {
            SpawnEnemy();

            spawnTimer = 0f;
            firstSpawn = false;
        }
    }

    // ---------- SPAWN ENEMY ----------

    private void SpawnEnemy()
    {
        if (enemyPrefab == null ||
            gateTarget == null ||
            playerTarget == null)
        {
            Debug.LogWarning(
                "EnemySpawner: Missing references!"
            );
            return;
        }

        Transform spawnPoint = GetSpawnPoint();

        if (spawnPoint == null)
        {
            Debug.LogWarning(
                "EnemySpawner: No spawn points assigned!"
            );
            return;
        }

        GameObject enemy = Instantiate(
            enemyPrefab,
            spawnPoint.position,
            Quaternion.identity
        );

        VikingEnemyReady enemyAI =
            enemy.GetComponent<VikingEnemyReady>();

        if (enemyAI == null)
        {
            enemyAI =
                enemy.GetComponentInChildren<VikingEnemyReady>();
        }

        if (enemyAI == null)
        {
            Debug.LogError(
                "Enemy prefab is missing VikingEnemyReady!"
            );

            Destroy(enemy);
            return;
        }

        // Send artifact choice directly to the enemy.
        enemyAI.SetArtifactChoice(selectedArtifact);

        // Set movement targets.
        enemyAI.SetTargets(gateTarget, playerTarget);

        Debug.Log(
            "Viking spawned: " + spawnPoint.name +
            " | Artifact: " + selectedArtifact
        );
    }

    // ---------- ARTIFACT ----------

    public void SetArtifactChoice(EgyptArtifactChoice choice)
    {
        selectedArtifact = choice;

        hasSpawnRateArtifact =
            choice == EgyptArtifactChoice.SunAmuletOfRa;

        Debug.Log(
            "SPAWNER ARTIFACT: " + selectedArtifact
        );

        Debug.Log(
            "Extra spawn rate: " +
            (hasSpawnRateArtifact ? "ACTIVE" : "INACTIVE")
        );
    }

    // ---------- SPAWN POINTS ----------

    private Transform GetSpawnPoint()
    {
        bool useCenter =
            Random.value < centerSpawnChance;

        Transform[] selectedPoints = useCenter
            ? centerSpawnPoints
            : sideSpawnPoints;

        if (!HasValidPoints(selectedPoints))
        {
            selectedPoints = useCenter
                ? sideSpawnPoints
                : centerSpawnPoints;
        }

        if (HasValidPoints(selectedPoints))
            return GetRandomValidPoint(selectedPoints);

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

    // ---------- START / STOP ----------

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

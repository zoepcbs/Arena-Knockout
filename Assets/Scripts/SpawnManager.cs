using UnityEngine;

// OpenAI Credit
public class SpawnManager : MonoBehaviour
{
    public GameObject objectPrefab;
    public Transform[] spawnPoints;

    [Header("Spawn Settings")]
    public float minSpawnInterval = 2f;
    public float maxSpawnInterval = 5f;

    public int totalEnemies = 5;
    public int maxEnemies = 2;
    public int absoluteMaxEnemies = 5;

    [Range(0f, 1f)]
    public float extraEnemyChance = 0.35f;

    [Header("Enemy Aggression (set per level)")]
    public float enemySpeed = 4f;
    public float enemyPushForce = 20f;
    public float enemyPushCooldown = 1.5f;

    private int enemiesSpawned = 0;
    private float spawnTimer = 0f;
    private float nextSpawnTime;

    private GameManager gameManager;

    void Start()
    {
        gameManager = FindFirstObjectByType<GameManager>();

        nextSpawnTime = Random.Range(
            minSpawnInterval,
            maxSpawnInterval
        );
    }

    void Update()
    {
        if (gameManager == null || !gameManager.isPlaying)
            return;

        if (enemiesSpawned >= totalEnemies)
            return;

        spawnTimer += Time.deltaTime;

        if (spawnTimer >= nextSpawnTime)
        {
            spawnTimer = 0f;

            nextSpawnTime = Random.Range(
                minSpawnInterval,
                maxSpawnInterval
            );

            SpawnObject();
        }
    }

    public void SpawnObject()
    {
        if (gameManager == null || !gameManager.isPlaying)
            return;

        if (objectPrefab == null || spawnPoints == null ||
            spawnPoints.Length == 0)
            return;

        if (enemiesSpawned >= totalEnemies)
            return;

        GameObject[] enemies =
            GameObject.FindGameObjectsWithTag("Enemy");

        int allowedEnemies = maxEnemies;

        // Chance to allow more than 2 enemies
        if (Random.value < extraEnemyChance)
        {
            allowedEnemies = absoluteMaxEnemies;
        }

        if (enemies.Length >= allowedEnemies)
            return;

        int randomIndex =
            Random.Range(0, spawnPoints.Length);

        Transform selectedSpawnPoint =
            spawnPoints[randomIndex];

        GameObject enemy = Instantiate(
            objectPrefab,
            selectedSpawnPoint.position,
            selectedSpawnPoint.rotation
        );

        EnemyMovement move = enemy.GetComponent<EnemyMovement>();
        if (move != null)
            move.moveSpeed = enemySpeed;

        EnemyPush push = enemy.GetComponent<EnemyPush>();
        if (push != null)
        {
            push.pushForce = enemyPushForce;
            push.pushCooldown = enemyPushCooldown;
        }

        enemiesSpawned++;

        Debug.Log(
            "Enemy Spawned: " +
            enemiesSpawned + "/" + totalEnemies
        );
    }
}

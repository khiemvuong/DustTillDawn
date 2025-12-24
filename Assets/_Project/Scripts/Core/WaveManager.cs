using UnityEngine;

/// <summary>
/// Wave Manager - Quản lý các đợt địch tấn công
/// Spawn logic và difficulty scaling
/// </summary>
public class WaveManager : MonoBehaviour
{
    [System.Serializable]
    public class Wave
    {
        public string waveName;
        public GameObject[] enemyPrefabs;
        public int[] enemyCounts;
        public float spawnInterval = 2f;
        public float waveDelay = 30f;
    }

    [Header("Wave Settings")]
    [SerializeField] private Wave[] waves;
    [SerializeField] private Transform[] spawnPoints;

    [Header("Current Wave")]
    private int currentWaveIndex = 0;
    private int enemiesSpawned = 0;
    private int enemiesAlive = 0;
    private float spawnTimer = 0f;
    private bool waveActive = false;
    private float waveDelayTimer = 0f;

    private static WaveManager _instance;
    public static WaveManager Instance
    {
        get
        {
            if (_instance == null)
            {
                _instance = FindObjectOfType<WaveManager>();
            }
            return _instance;
        }
    }

    void Awake()
    {
        if (_instance != null && _instance != this)
        {
            Destroy(gameObject);
            return;
        }
        _instance = this;
    }

    void Update()
    {
        if (GameLoop.Instance == null) return;
        if (GameLoop.Instance.CurrentState != GameLoop.GameState.Playing) return;

        if (!waveActive)
        {
            waveDelayTimer += Time.deltaTime;
            if (waveDelayTimer >= GetCurrentWaveDelay())
            {
                StartNextWave();
            }
        }
        else
        {
            UpdateWaveSpawning();
        }
    }

    private void UpdateWaveSpawning()
    {
        if (currentWaveIndex >= waves.Length) return;

        Wave currentWave = waves[currentWaveIndex];
        int totalEnemiesToSpawn = GetTotalEnemiesInWave(currentWave);

        if (enemiesSpawned < totalEnemiesToSpawn)
        {
            spawnTimer += Time.deltaTime;
            if (spawnTimer >= currentWave.spawnInterval)
            {
                SpawnEnemy();
                spawnTimer = 0f;
            }
        }
        else if (enemiesAlive <= 0)
        {
            EndWave();
        }
    }

    public void StartNextWave()
    {
        if (currentWaveIndex >= waves.Length)
        {
            Debug.Log("All waves completed!");
            return;
        }

        waveActive = true;
        waveDelayTimer = 0f;
        enemiesSpawned = 0;
        enemiesAlive = 0;

        Debug.Log($"Wave {currentWaveIndex + 1} started!");

        if (GameLoop.Instance != null)
        {
            // Notify GameLoop về wave mới
        }
    }

    private void SpawnEnemy()
    {
        if (currentWaveIndex >= waves.Length) return;

        Wave currentWave = waves[currentWaveIndex];

        // Chọn random enemy type từ wave
        int randomEnemyIndex = Random.Range(0, currentWave.enemyPrefabs.Length);
        GameObject enemyPrefab = currentWave.enemyPrefabs[randomEnemyIndex];

        // Chọn random spawn point
        Transform spawnPoint = spawnPoints[Random.Range(0, spawnPoints.Length)];

        // Spawn enemy
        GameObject enemy = Instantiate(enemyPrefab, spawnPoint.position, Quaternion.identity);

        enemiesSpawned++;
        enemiesAlive++;

        Debug.Log($"Spawned enemy {enemiesSpawned}. Alive: {enemiesAlive}");
    }

    private void EndWave()
    {
        waveActive = false;
        currentWaveIndex++;

        Debug.Log($"Wave {currentWaveIndex} completed!");

        // Reward player
        if (GameLoop.Instance != null)
        {
            GameLoop.Instance.AddMana(100); // Bonus mana
        }
    }

    public void OnEnemyDeath()
    {
        enemiesAlive--;
        Debug.Log($"Enemy died. Remaining: {enemiesAlive}");
    }

    private int GetTotalEnemiesInWave(Wave wave)
    {
        int total = 0;
        foreach (int count in wave.enemyCounts)
        {
            total += count;
        }
        return total;
    }

    private float GetCurrentWaveDelay()
    {
        if (currentWaveIndex < waves.Length)
        {
            return waves[currentWaveIndex].waveDelay;
        }
        return 30f;
    }

    #region Getters
    public int CurrentWaveIndex => currentWaveIndex;
    public int EnemiesAlive => enemiesAlive;
    public bool IsWaveActive => waveActive;
    #endregion
}

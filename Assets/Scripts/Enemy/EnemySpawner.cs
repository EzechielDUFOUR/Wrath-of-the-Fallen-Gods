
using UnityEngine;

public class EnemySpawner : MonoBehaviour
{
    private GameObject enemyPrefab;
    [SerializeField] private float spawnRate = .001f, spawnRadius = 40f, spawnOffset = 10f; // spawnRate = temps entre deux spawns
    private float spawnTimer, increaseSpawnRateTimer;
    [Tooltip("Time to wait to increase spawnRate")]
    [SerializeField] private float increaseSpawnRateInterval = 30f;
    [SerializeField] private float maxSpawnRate = 5f;
    [SerializeField] private float maxEnnemies = 150f;
    [SerializeField] private float gameTime;
    [SerializeField] private float difficulty;
    public Transform enemyParent;
    public Transform lootParent;
    public Transform indicatorParent;
    public LayerMask groundMask;
    public MobTable mobTable;
    public bool isPlayerDead = false;
    
    void Start()
    {
        spawnTimer = 0f;
        increaseSpawnRateTimer = 0f;
    }

    void OnEnable()
    {
        PlayerHealth.OnPlayerDeath += HandlePlayerDeath;
    }

    void OnDisable()
    {
        PlayerHealth.OnPlayerDeath -= HandlePlayerDeath;
    }

    private void HandlePlayerDeath()
    {
        isPlayerDead = true;
    }

    void Update()
    {
        if(isPlayerDead == true) return;
        // On fait spawn dans un spawnradius des ennemis avec spawnrate
        gameTime += Time.deltaTime;
        spawnTimer += Time.deltaTime;

        difficulty = Mathf.Min(gameTime / increaseSpawnRateInterval, 40); 
        spawnRate = Mathf.Min(1f + difficulty * 0.1f, maxSpawnRate);
        maxEnnemies = 20 + (int)(difficulty*5);

        if (spawnTimer >= 1/spawnRate && enemyParent.childCount < maxEnnemies)
        {
            SpawnEnemy();

            spawnTimer = 0f;
        }

        increaseSpawnRateTimer += Time.deltaTime;
        if (increaseSpawnRateTimer > increaseSpawnRateInterval && spawnRate < maxSpawnRate)
        {
            spawnRate *= 1 + difficulty * 0.2f;
            increaseSpawnRateTimer = 0f;
        }
    }

    private void SpawnEnemy()
    {
        var gm = GameManager.Instance;
        if (gm == null || gm.player == null) return;
        
        Transform player = GameManager.Instance.player.transform;
        enemyPrefab = mobTable.Roll();
        SpawnEnemy(player.position, spawnRadius, enemyPrefab, spawnOffset);
    }

    public void SpawnEnemy(Vector3 center, float radius, GameObject enemyPrefab_, float spawnOffset_)
    {
        var gm = GameManager.Instance;
        if (gm == null || gm.player == null) return;

        Transform player = GameManager.Instance.player.transform;
        Vector2 randomCircle = Random.insideUnitCircle.normalized * Random.Range(spawnOffset_, radius);
        Vector3 spawnPos = center + new Vector3(randomCircle.x, 0f, randomCircle.y);
        spawnPos.y = center.y + radius;

        RaycastHit hit;
        if (Physics.Raycast(spawnPos, Vector3.down, out hit, 2 * radius, groundMask))
        {
            spawnPos.y = hit.point.y;

            GameObject enemyGO = Instantiate(enemyPrefab_, spawnPos, Quaternion.identity, enemyParent);
            EnemyHealth enemyHealth = enemyGO.GetComponent<EnemyHealth>();
            enemyGO.GetComponent<EnemyBehaviour>().player = player;
            enemyHealth.lootParent = lootParent;
            enemyHealth.maxHealth = enemyHealth.enemyType.enemyMaxHealth * (1 + difficulty * 0.2f);
            enemyHealth.currentHealth = enemyHealth.maxHealth;
            enemyHealth.indicatorParent = indicatorParent;
            EnemyData data = enemyHealth.enemyType;
            enemyGO.GetComponentInChildren<EnemyAttack>().enemyData = data;
        }
    }
}

// plus tard, on devra gérer des waves plutôt que des ennemis seuls.
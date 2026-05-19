using System.Collections.Generic;
using UnityEngine;

public class EnemySpawner : MonoBehaviour
{
    [System.Serializable]
    public class SwarmConfig
    {
        public string swarmName;
        public int mobIndexInTable;   
        public int spawnCount;         
    }

    [Header("Configuration du Flux Continu")]
    [SerializeField] private MobTable globalMobTable; 
    [SerializeField] private float startSpawnInterval = 3f; 
    [SerializeField] private float statIncreasePerSecond = 0.003f; 

    [Header("Configuration des Swarms")]
    [SerializeField] private float swarmInterval = 45f;
    [SerializeField] private float swarmDuration = 20f; 
    [SerializeField] private List<SwarmConfig> swarmTypes = new List<SwarmConfig>(); 
    [SerializeField] private int mixedSwarmGroupSize = 15;
    [SerializeField] private float spawnRateSwarms = 0.2f; 

    [Header("Spawn Settings")]
    [SerializeField] private float spawnRadius = 70f;
    [SerializeField] private float spawnOffset = 25f;   
    [SerializeField] private int maxEnemiesCap = 1000; 

    [Header("References")]
    public Transform enemyParent;
    public Transform lootParent;
    public Transform indicatorParent;
    public LayerMask groundMask;
    public bool isPlayerDead = false;

    
    private float gameTime;
    private float spawnTimer;
    private float swarmTimer;
    private int currentSwarmIndex = 0;
    private int currentActiveEnemies = 0; 

    private float waveSizeMultiplier = 1f; 
    private float statMultiplier = 1f;

    void Start()
    {
        spawnTimer = 0f;
        swarmTimer = 0f;
        gameTime = 0f;    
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
    
    public void EnemyDied()
    {
        currentActiveEnemies = Mathf.Max(0, currentActiveEnemies - 1);
    }

    void Update()
    {
        if (isPlayerDead) return;
        gameTime += Time.deltaTime;
        spawnTimer += Time.deltaTime;
       
        float progression = gameTime / 600f; 
        statMultiplier = 1f + (gameTime * statIncreasePerSecond); 
        
        HandleContinuousSpawn(progression);
        HandleSwarmLogic();
    }

    private void HandleContinuousSpawn(float progression)
    {
        if (globalMobTable == null || GameManager.Instance == null || GameManager.Instance.player == null) 
            return;
        if (currentActiveEnemies >= maxEnemiesCap) 
            return;

        

        float minInterval = Mathf.Max(0.5f, startSpawnInterval * 0.2f); 
        float currentInterval = Mathf.Lerp(startSpawnInterval, minInterval, progression);

        if (spawnTimer >= currentInterval)
        {
            if (globalMobTable.entries.Count > 0)
            {
                int randomIndex = Random.Range(0, globalMobTable.entries.Count);
                GameObject enemyPrefab = globalMobTable.entries[randomIndex].enemy.enemyPrefab;
                
                if (enemyPrefab != null)
                {
                    Transform player = GameManager.Instance.player.transform;
                    SpawnEnemy(player.position, spawnRadius, enemyPrefab, spawnOffset);
                }
            }
            spawnTimer = 0f;
        }
    }

  private void HandleSwarmLogic()
{
   

    swarmTimer += Time.deltaTime;

    if (swarmTimer >= swarmInterval)
    {
        swarmTimer = 0f;

        if (currentSwarmIndex < 3 && currentSwarmIndex < swarmTypes.Count)
        {
            StartCoroutine(SpawnSwarmRoutine(swarmTypes[currentSwarmIndex], false));
            currentSwarmIndex++;
        }
        else
        {
            StartCoroutine(SpawnSwarmRoutine(null, true));
            currentSwarmIndex = 0;
            waveSizeMultiplier += 0.2f;
        }
    }
}

    private System.Collections.IEnumerator SpawnSwarmRoutine(SwarmConfig config, bool isMixed)
    {
        float elapsed = 0f;
      
        if (!isMixed && config != null)
        {
            int totalToSpawn = Mathf.RoundToInt(config.spawnCount * waveSizeMultiplier);
            int spawned = 0;

            while (elapsed < swarmDuration && spawned < totalToSpawn)
            {
                if (globalMobTable != null && globalMobTable.entries.Count > config.mobIndexInTable)
                {
                    GameObject enemyPrefab = globalMobTable.entries[config.mobIndexInTable].enemy.enemyPrefab;
                    Transform player = GameManager.Instance.player.transform;
                    
                    SpawnEnemy(player.position, spawnRadius, enemyPrefab, spawnOffset);
                    spawned++;
                }
                yield return new WaitForSeconds(spawnRateSwarms);
                elapsed += spawnRateSwarms;
            }
        }
        else
        {
            int totalToSpawnEach = Mathf.RoundToInt(mixedSwarmGroupSize * waveSizeMultiplier);
            int spawned = 0;

            float mixedSpawnRate = spawnRateSwarms * 2f;

            while (elapsed < swarmDuration && spawned < totalToSpawnEach)
            {
                Transform player = GameManager.Instance.player.transform;
                for (int i = 0; i < globalMobTable.entries.Count; i++)
                {
                    GameObject enemyPrefab = globalMobTable.entries[i].enemy.enemyPrefab;
                    if (enemyPrefab != null)
                    {
                        SpawnEnemy(player.position, spawnRadius, enemyPrefab, spawnOffset);
                    }
                }
                spawned++;
                yield return new WaitForSeconds(mixedSpawnRate); 
                elapsed += mixedSpawnRate;
            }
        }

    }

    public void SpawnEnemy(Vector3 center, float radius, GameObject enemyPrefab_, float spawnOffset_)
    {
        var gm = GameManager.Instance;
        if (gm == null || gm.player == null) return;

        Transform player = gm.player.transform;
        Vector2 randomCircle = Random.insideUnitCircle.normalized * Random.Range(spawnOffset_, radius);
        Vector3 spawnPos = center + new Vector3(randomCircle.x, 0f, randomCircle.y);
        spawnPos.y = center.y + radius;

        RaycastHit hit;
        if (Physics.Raycast(spawnPos, Vector3.down, out hit, 2 * radius, groundMask))
        {
            spawnPos.y = hit.point.y;

            GameObject enemyGO = Instantiate(enemyPrefab_, spawnPos, Quaternion.identity, enemyParent);
            currentActiveEnemies++; 

            EnemyHealth enemyHealth = enemyGO.GetComponent<EnemyHealth>();
            enemyGO.GetComponent<EnemyBehaviour>().player = player;
            enemyHealth.lootParent = lootParent;
            
            enemyHealth.maxHealth = enemyHealth.enemyType.enemyMaxHealth * statMultiplier;
            enemyHealth.currentHealth = enemyHealth.maxHealth;
            
            enemyHealth.indicatorParent = indicatorParent;
            EnemyData data = enemyHealth.enemyType; 
      
            enemyGO.GetComponentInChildren<EnemyAttack>().enemyData = data;
        }
    }
}
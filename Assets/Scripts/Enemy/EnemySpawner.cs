using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemySpawner : MonoBehaviour
{
    [Header("Mob Table")]
    [Tooltip("Table des mobs (doit contenir au moins 3 types)")]
    [SerializeField] private MobTable mobTable;

    [Header("Spawn Scaling")]
    [Tooltip("Intervalle initial entre cycles (sec)")]
    [SerializeField] private float startSpawnInterval = 3f;
    [Tooltip("Facteur appliqué à startSpawnInterval pour obtenir l'intervalle minimal (clampé)")]
    [SerializeField] private float minSpawnIntervalFactor = 0.2f;
    [Tooltip("Intervalle minimal absolu (sec)")]
    [SerializeField] private float minSpawnIntervalAbsolute = 0.5f;
    [Tooltip("Augmentation du multiplicateur de vie par seconde")]
    [SerializeField] private float statIncreasePerSecond = 0.003f;
    [Tooltip("Augmentation du nombre d'ennemis par cycle par seconde")]
    [SerializeField] private float spawnCountIncreasePerSecond = 0.005f;

    [Header("Swarm Settings")]
    [SerializeField] private float swarmInterval = 45f;
    [SerializeField] private float swarmDuration = 20f;
    [SerializeField] private float spawnRateSwarms = 0.2f; // intervalle entre spawns pendant un Swarm

    [Header("Spawn Settings")]
    [SerializeField] private float spawnRadius = 70f;
    [SerializeField] private float spawnOffset = 25f;
    [SerializeField] private int maxEnemiesCap = 1000;

    [Header("References")]
    public Transform enemyParent;
    public Transform lootParent;
    public Transform indicatorParent;
    public LayerMask groundMask;

    [Header("Endgame Overdrive (7min30+)")]
    [Tooltip("Temps avant le début du boost exponentiel (450s = 7m30s)")]
    [SerializeField] private float endgameTriggerTime = 450f;
    [Tooltip("Intervalle de temps pour chaque nouveau palier de boost (sec)")]
    [SerializeField] private float endgameInterval = 30f;

    // Runtime
    private float gameTime = 0f;
    private float statMultiplier = 1f;
    private int currentActiveEnemies = 0;

    private bool isPlayerDead = false;
    private bool isInSwarm = false;

    // Multiplicateurs de l'endgame (par défaut à 1)
    private float endgameStatMultiplier = 1f; // Appliqué sur PV, Dégâts, Vitesse
    private float endgameSpawnSpeedMultiplier = 1f; // Réduit le temps d'attente (spawn plus rapide)

    private Coroutine spawnRoutine;
    private Coroutine swarmRoutine;

    void Start()
    {
        StartSpawning();
    }

    void OnEnable()
    {
        PlayerHealth.OnPlayerDeath += HandlePlayerDeath;
        EnemyHealth.OnEnemyDied += OnEnemyHealthDied;
    }

    void OnDisable()
    {
        PlayerHealth.OnPlayerDeath -= HandlePlayerDeath;
        EnemyHealth.OnEnemyDied -= OnEnemyHealthDied;
    }

    private void HandlePlayerDeath()
    {
        isPlayerDead = true;
        StopAllCoroutines();
    }

    private void OnEnemyHealthDied()
    {
        EnemyDied();
    }

    public void EnemyDied()
    {
        currentActiveEnemies = Mathf.Max(0, currentActiveEnemies - 1);
    }

    private void StartSpawning()
    {
        if (spawnRoutine == null)
            spawnRoutine = StartCoroutine(SpawnLoop());

        if (swarmRoutine == null)
            swarmRoutine = StartCoroutine(SwarmController());
    }

    void Update()
    {
        if (isPlayerDead) return;

        gameTime += Time.deltaTime;
        statMultiplier = 1f + (gameTime * statIncreasePerSecond);


        if (gameTime >= endgameTriggerTime)
        {
            
            float timePastTrigger = gameTime - endgameTriggerTime;
            int currentPalier = Mathf.FloorToInt(timePastTrigger / endgameInterval) + 1;

            float targetMultiplier = Mathf.Pow(2f, currentPalier);

            // Si le palier a changé, on applique le boost
            if (targetMultiplier != endgameStatMultiplier)
            {
                endgameStatMultiplier = targetMultiplier;
                endgameSpawnSpeedMultiplier = targetMultiplier; 
                
                Debug.LogWarning($"[ENDGAME OVERDRIVE] Palier {currentPalier} activé ! Multiplicateur actuel : x{endgameStatMultiplier}");
                
                // Optionnel : Tu peux booster les ennemis déjà présents sur le terrain ici si nécessaire
                ApplyEndgameBoostToExistingEnemies();
            }
        }
    }

    private IEnumerator SpawnLoop()
    {
        if (mobTable == null || mobTable.entries == null || mobTable.entries.Count < 3)
        {
            Debug.LogWarning("[EnemySpawner] mobTable invalide ou contient moins de 3 entrées.");
        }

        while (!isPlayerDead)
        {
            if (GameManager.Instance == null || GameManager.Instance.player == null)
            {
                yield return null;
                continue;
            }

            if (mobTable == null || mobTable.entries == null || mobTable.entries.Count == 0)
            {
                yield return new WaitForSeconds(1f);
                continue;
            }

            float progression = Mathf.Clamp01(gameTime / 600f);
            float minInterval = Mathf.Max(minSpawnIntervalAbsolute, startSpawnInterval * minSpawnIntervalFactor);
            float normalCycleInterval = Mathf.Lerp(startSpawnInterval, minInterval, progression);

            int spawnPerCycle = Mathf.Max(1, Mathf.RoundToInt(1f + gameTime * spawnCountIncreasePerSecond));

            for (int i = 0; i < spawnPerCycle; i++)
            {
                if (isPlayerDead) yield break;

                if (currentActiveEnemies >= maxEnemiesCap)
                {
                    yield return new WaitForSeconds(1f);
                    break;
                }

                int prefabIndex = DetermineMobIndex();
                prefabIndex = Mathf.Clamp(prefabIndex, 0, mobTable.entries.Count - 1);
                GameObject prefab = mobTable.entries[prefabIndex].enemy.enemyPrefab;
                if (prefab != null)
                {
                    SpawnEnemy(GameManager.Instance.player.transform.position, spawnRadius, prefab, spawnOffset);
                }

                float spacing = isInSwarm ? spawnRateSwarms : Mathf.Clamp(normalCycleInterval / spawnPerCycle, 0.05f, normalCycleInterval);
                
                // APPLICATION DU BOOST DE VITESSE DE SPAWN : On divise le temps d'attente par le multiplicateur endgame
                spacing /= endgameSpawnSpeedMultiplier;
                
                spacing = Mathf.Max(0.01f, spacing);
                yield return new WaitForSeconds(spacing);
            }
        }
    }

    private IEnumerator SwarmController()
    {
        while (!isPlayerDead)
        {
            yield return new WaitForSeconds(swarmInterval);
            if (isPlayerDead) yield break;
            isInSwarm = true;
            float end = Time.time + swarmDuration;
            while (Time.time < end && !isPlayerDead)
            {
                yield return null;
            }
            isInSwarm = false;
        }
    }

    private int DetermineMobIndex()
    {
        int stage = Mathf.FloorToInt(gameTime / swarmInterval);
        if (mobTable == null || mobTable.entries == null || mobTable.entries.Count == 0) return 0;

        if (stage < 3)
        {
            int index = stage;
            if (index >= mobTable.entries.Count) index = 0;
            return index;
        }
        return UnityEngine.Random.Range(0, mobTable.entries.Count);
    }

    public void SpawnEnemy(Vector3 center, float radius, GameObject enemyPrefab_, float spawnOffset_)
    {
        if (GameManager.Instance == null || GameManager.Instance.player == null || enemyPrefab_ == null) return;

        Transform player = GameManager.Instance.player.transform;
        Vector2 randomCircle = UnityEngine.Random.insideUnitCircle.normalized * UnityEngine.Random.Range(spawnOffset_, radius);
        Vector3 spawnPos = center + new Vector3(randomCircle.x, 0f, randomCircle.y);
        spawnPos.y = center.y + radius;

        RaycastHit hit;
        if (Physics.Raycast(spawnPos, Vector3.down, out hit, radius * 2f, groundMask))
        {
            spawnPos.y = hit.point.y;
            GameObject enemyGO = Instantiate(enemyPrefab_, spawnPos, Quaternion.identity, enemyParent);
            currentActiveEnemies++;

            EnemyBehaviour eb = enemyGO.GetComponent<EnemyBehaviour>();
            if (eb != null) eb.player = player;

            EnemyHealth eh = enemyGO.GetComponent<EnemyHealth>();

            EnemyData resolvedData = null;
            if (mobTable != null && mobTable.entries != null)
            {
                foreach (var entry in mobTable.entries)
                {
                    if (entry == null || entry.enemy == null) continue;
                    if (entry.enemy.enemyPrefab == enemyPrefab_)
                    {
                        resolvedData = entry.enemy;
                        break;
                    }
                }
            }

            if (eh != null)
            {
                if (resolvedData != null) eh.enemyType = resolvedData;
                eh.lootParent = lootParent;
                eh.indicatorParent = indicatorParent;
                if (eh.enemyType != null)
                {
                    
                    eh.maxHealth = eh.enemyType.enemyMaxHealth * statMultiplier * endgameStatMultiplier;
                    eh.currentHealth = eh.maxHealth;
                }
            }

            if (eb != null && resolvedData != null)
            {
                eb.enemyType = resolvedData;
                
            }

            EnemyAttack attack = enemyGO.GetComponentInChildren<EnemyAttack>();
            if (attack != null && resolvedData != null)
            {
                attack.enemyData = resolvedData;
                
                
            }

            float finalStatMultiplier = statMultiplier * endgameStatMultiplier;

            MonoBehaviour[] comps = enemyGO.GetComponents<MonoBehaviour>();
            foreach (var comp in comps)
            {
                if (comp == null) continue;
                var m = comp.GetType().GetMethod("Initialize");
                if (m != null)
                {
                    try
                    {
                        var parameters = m.GetParameters();
                        if (parameters.Length == 3)
                            m.Invoke(comp, new object[] { player, finalStatMultiplier, lootParent });
                        else if (parameters.Length == 2)
                            m.Invoke(comp, new object[] { player, finalStatMultiplier });
                        else if (parameters.Length == 1)
                            m.Invoke(comp, new object[] { player });
                        else
                            m.Invoke(comp, null);
                    }
                    catch (Exception ex)
                    {
                        Debug.LogWarning($"[EnemySpawner] Erreur lors de l'appel Initialize sur {comp.GetType().Name}: {ex.Message}");
                    }
                }
            }
        }
    }


    private void ApplyEndgameBoostToExistingEnemies()
    {
        if (enemyParent == null) return;

        foreach (Transform child in enemyParent)
        {
        
            EnemyHealth eh = child.GetComponent<EnemyHealth>();
            if (eh != null && eh.enemyType != null)
            {
                float previousMax = eh.maxHealth;
                eh.maxHealth = eh.enemyType.enemyMaxHealth * statMultiplier * endgameStatMultiplier;
                
                eh.currentHealth *= (eh.maxHealth / previousMax); 
            }

        }
    }
}
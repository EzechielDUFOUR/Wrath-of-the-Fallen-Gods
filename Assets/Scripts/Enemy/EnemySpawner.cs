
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

    // Runtime
    private float gameTime = 0f;
    private float statMultiplier = 1f;
    private int currentActiveEnemies = 0;

    private bool isPlayerDead = false;
    private bool isInSwarm = false;

    private Coroutine spawnRoutine;
    private Coroutine swarmRoutine;

    void Start()
    {
        // Lance les routines (elles attendront la disponibilité du joueur si nécessaire)
        StartSpawning();
    }

    void OnEnable()
    {
        PlayerHealth.OnPlayerDeath += HandlePlayerDeath;
        EnemyHealth.OnEnemyDied += OnEnemyHealthDied; // fallback si les ennemis utilisent cet event
    }

    void OnDisable()
    {
        PlayerHealth.OnPlayerDeath -= HandlePlayerDeath;
        EnemyHealth.OnEnemyDied -= OnEnemyHealthDied;
    }

    private void HandlePlayerDeath()
    {
        // Arrêt immédiat des spawns
        isPlayerDead = true;
        StopAllCoroutines();
    }

    private void OnEnemyHealthDied()
    {
        EnemyDied();
    }

    /// <summary>
    /// Appelée par les ennemis à leur mort pour décrémenter le compteur actif.
    /// </summary>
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
        // Met à jour le temps de jeu et le multiplicateur de stats
        gameTime += Time.deltaTime;
        statMultiplier = 1f + (gameTime * statIncreasePerSecond);
    }

    /// <summary>
    /// Boucle principale de spawn : gère à la fois le flux continu et adapte son comportement
    /// en fonction du mode Swarm (isInSwarm) et de la progression temporelle.
    /// </summary>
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
                yield return null; // attendre que le player soit prêt
                continue;
            }

            if (mobTable == null || mobTable.entries == null || mobTable.entries.Count == 0)
            {
                yield return new WaitForSeconds(1f);
                continue;
            }

            // Calculs d'intervalle et de progression
            float progression = Mathf.Clamp01(gameTime / 600f);
            float minInterval = Mathf.Max(minSpawnIntervalAbsolute, startSpawnInterval * minSpawnIntervalFactor);
            float normalCycleInterval = Mathf.Lerp(startSpawnInterval, minInterval, progression);

            // Nombre d'ennemis par cycle (augmente dans le temps)
            int spawnPerCycle = Mathf.Max(1, Mathf.RoundToInt(1f + gameTime * spawnCountIncreasePerSecond));

            for (int i = 0; i < spawnPerCycle; i++)
            {
                if (isPlayerDead) yield break;

                if (currentActiveEnemies >= maxEnemiesCap)
                {
                    // On attend un peu si on a atteint la limite
                    yield return new WaitForSeconds(1f);
                    break;
                }

                // Choix du prefab selon la vague courante
                int prefabIndex = DetermineMobIndex();
                prefabIndex = Mathf.Clamp(prefabIndex, 0, mobTable.entries.Count - 1);
                GameObject prefab = mobTable.entries[prefabIndex].enemy.enemyPrefab;
                if (prefab != null)
                {
                    SpawnEnemy(GameManager.Instance.player.transform.position, spawnRadius, prefab, spawnOffset);
                }

                // Espacement adaptatif entre chaque spawn dans le cycle
                float spacing = isInSwarm ? spawnRateSwarms : Mathf.Clamp(normalCycleInterval / spawnPerCycle, 0.05f, normalCycleInterval);
                spacing = Mathf.Max(0.01f, spacing);
                yield return new WaitForSeconds(spacing);
            }
            // Pas d'attente supplémentaire : la somme des spacings ≈ durée du cycle normal
        }
    }

    /// <summary>
    /// Contrôle périodique des Swarms : toutes les `swarmInterval`, active un Swarm pendant `swarmDuration`.
    /// Le SpawnLoop lit `isInSwarm` pour accélérer le rythme sans interruption.
    /// </summary>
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
                yield return null; // SpawnLoop s'adapte en lisant isInSwarm
            }
            isInSwarm = false;
        }
    }

    /// <summary>
    /// Détermine l'index du mob à spawn en fonction de la vague temporelle demandée.
    /// Vague 1: index 0; Vague 2: index 1; Vague 3: index 2; Vague 4+: mixte aléatoire.
    /// </summary>
    private int DetermineMobIndex()
    {
        int stage = Mathf.FloorToInt(gameTime / swarmInterval); // 0 => vague1, 1=>vague2, 2=>vague3, 3+ => mixte
        if (mobTable == null || mobTable.entries == null || mobTable.entries.Count == 0) return 0;

        if (stage < 3)
        {
            int index = stage;
            if (index >= mobTable.entries.Count) index = 0;
            return index;
        }
        return UnityEngine.Random.Range(0, mobTable.entries.Count);
    }

    /// <summary>
    /// Méthode publique obligatoire : calcule la position en anneau, ajuste au sol (raycast)
    /// et initialise l'ennemi (références + application du statMultiplier).
    /// </summary>
    public void SpawnEnemy(Vector3 center, float radius, GameObject enemyPrefab_, float spawnOffset_)
    {
        if (GameManager.Instance == null || GameManager.Instance.player == null || enemyPrefab_ == null) return;

        Transform player = GameManager.Instance.player.transform;
        Vector2 randomCircle = UnityEngine.Random.insideUnitCircle.normalized * UnityEngine.Random.Range(spawnOffset_, radius);
        Vector3 spawnPos = center + new Vector3(randomCircle.x, 0f, randomCircle.y);
        spawnPos.y = center.y + radius; // se placer en hauteur

        RaycastHit hit;
        if (Physics.Raycast(spawnPos, Vector3.down, out hit, radius * 2f, groundMask))
        {
            spawnPos.y = hit.point.y;
            GameObject enemyGO = Instantiate(enemyPrefab_, spawnPos, Quaternion.identity, enemyParent);
            currentActiveEnemies++;

            // Assignations directes pour compatibilité
            EnemyBehaviour eb = enemyGO.GetComponent<EnemyBehaviour>();
            if (eb != null) eb.player = player;

            EnemyHealth eh = enemyGO.GetComponent<EnemyHealth>();

            // Tenter de trouver l'EnemyData correspondant dans la mobTable pour l'assigner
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
                    eh.maxHealth = eh.enemyType.enemyMaxHealth * statMultiplier;
                    eh.currentHealth = eh.maxHealth;
                }
            }

            // Assigner enemyType à EnemyBehaviour si présent
            if (eb != null && resolvedData != null)
            {
                eb.enemyType = resolvedData;
            }

            // Assigner enemyData à EnemyAttack si présent
            EnemyAttack attack = enemyGO.GetComponentInChildren<EnemyAttack>();
            if (attack != null && resolvedData != null)
            {
                attack.enemyData = resolvedData;
            }

            // Si le prefab expose une méthode `Initialize(...)`, on tente l'appel (réflexion, safe)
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
                            m.Invoke(comp, new object[] { player, statMultiplier, lootParent });
                        else if (parameters.Length == 2)
                            m.Invoke(comp, new object[] { player, statMultiplier });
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
}
                            
// using System.Data.Common;
// using UnityEngine;

// public class EnemySpawner : MonoBehaviour
// {
//     private GameObject enemyPrefab;
//     [SerializeField] private float spawnRate = .001f, spawnRadius = 40f, spawnOffset = 10f; // spawnRate = temps entre deux spawns
//     private float spawnTimer, increaseSpawnRateTimer;
//     [Tooltip("Time to wait to increase spawnRate")]
//     [SerializeField] private float increaseSpawnRateInterval = 30f;
//     public Transform enemyParent;
//     public Transform lootParent;
//     public LayerMask groundMask;
//     public MobTable mobTable;
    
//     void Start()
//     {
//         spawnTimer = 0f;
//         increaseSpawnRateTimer = 0f;
//     }

//     void Update()
//     {
//         // On fait spawn dans un spawnradius des ennemis avec spawnrate
//         spawnTimer += Time.deltaTime; // On ajoute le temps écoulé entre deux frames
//         if(spawnTimer >= 1/spawnRate)
//         {
//             SpawnEnemy();
            
//             spawnTimer = 0f;
//         }

//         // On augmente la difficulté 

//         increaseSpawnRateTimer += Time.deltaTime;
//         if(increaseSpawnRateTimer > increaseSpawnRateInterval)
//         {
//             spawnRate = spawnRate * 1.2f;
//             increaseSpawnRateTimer = 0f;
//         }
//     }

//     void SpawnEnemy()
//     {
//         Transform player = GameManager.Instance.player.transform;
//         Vector2 randomCircle = Random.insideUnitCircle.normalized * Random.Range(spawnOffset, spawnRadius); // On définit des positions aléatoires et XZ
//         Vector3 spawnPos = player.position + new Vector3(randomCircle.x, 0f, randomCircle.y);// On crée un cercle de spawn autour du joueur
//         spawnPos.y = player.position.y + spawnRadius; // On place le raycast au dessus du joueur

//         RaycastHit hit;
//         if (Physics.Raycast(spawnPos, Vector3.down, out hit, 2*spawnRadius, groundMask)) // On projette le raycast et on cherche une collision entre celui ci et le terrain
//         {
//             enemyPrefab = mobTable.Roll();
//             spawnPos.y = hit.point.y; // la hauteur de spawn de l'ennemi est le point d'intersection entre le raycast et le terrain
            
//             GameObject enemyGO = Instantiate(enemyPrefab, spawnPos, Quaternion.identity, enemyParent); // quaternion == rotation de l'obj, .identity = pas de rotation. Il sera instancié en tant que fils du enemyparent
//             enemyGO.GetComponent<EnemyBehaviour>().player = player; // On assigne le player au Transform player dans le component enemybehaviour
//             enemyGO.GetComponent<EnemyHealth>().lootParent = lootParent; // On assigne le lootParent utilisé dans le enemy instancié
//             EnemyData data = enemyGO.GetComponent<EnemyHealth>().enemyType;
//             enemyGO.GetComponentInChildren<EnemyAttack>().enemyData = data; // on assigne le enemydata dans enemyattack
//         }
//     }
// }

using System.Data.Common;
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
    [SerializeField] private float enemyMaxHealth;
    public Transform lootParent;
    public LayerMask groundMask;
    public MobTable mobTable;
    
    void Start()
    {
        spawnTimer = 0f;
        increaseSpawnRateTimer = 0f;
    }

    void Update()
    {
        // On fait spawn dans un spawnradius des ennemis avec spawnrate
        gameTime += Time.deltaTime;
        spawnTimer += Time.deltaTime;

        difficulty = Mathf.Min(gameTime / 30, 40); 
        enemyMaxHealth *= 1 + difficulty * 0.2f; 
        spawnRate = Mathf.Min(1f + difficulty * 0.2f, maxSpawnRate);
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

        // ANCIENNE VERSION         
        // spawnTimer += Time.deltaTime; // On ajoute le temps écoulé entre deux frames
        // if(spawnTimer >= 1/spawnRate);
        // {
        //     SpawnEnemy();
            
        //     spawnTimer = 0f;
        // }

        // // On augmente la difficulté 

        // increaseSpawnRateTimer += Time.deltaTime;
        // if(increaseSpawnRateTimer > increaseSpawnRateInterval)
        // {
        //     spawnRate *= 1.2f;
        //     increaseSpawnRateTimer = 0f;
        // }
    }

    void SpawnEnemy()
    {
        Transform player = GameManager.Instance.player.transform;
        Vector2 randomCircle = Random.insideUnitCircle.normalized * Random.Range(spawnOffset, spawnRadius); // On définit des positions aléatoires et XZ
        Vector3 spawnPos = player.position + new Vector3(randomCircle.x, 0f, randomCircle.y);// On crée un cercle de spawn autour du joueur
        spawnPos.y = player.position.y + spawnRadius; // On place le raycast au dessus du joueur

        RaycastHit hit;
        if (Physics.Raycast(spawnPos, Vector3.down, out hit, 2*spawnRadius, groundMask)) // On projette le raycast et on cherche une collision entre celui ci et le terrain
        {
            enemyPrefab = mobTable.Roll();
            spawnPos.y = hit.point.y; // la hauteur de spawn de l'ennemi est le point d'intersection entre le raycast et le terrain
            
            GameObject enemyGO = Instantiate(enemyPrefab, spawnPos, Quaternion.identity, enemyParent); // quaternion == rotation de l'obj, .identity = pas de rotation. Il sera instancié en tant que fils du enemyparent
            enemyGO.GetComponent<EnemyBehaviour>().player = player; // On assigne le player au Transform player dans le component enemybehaviour
            enemyGO.GetComponent<EnemyHealth>().lootParent = lootParent; // On assigne le lootParent utilisé dans le enemy instancié
            EnemyData data = enemyGO.GetComponent<EnemyHealth>().enemyType;
            enemyGO.GetComponentInChildren<EnemyAttack>().enemyData = data; // on assigne le enemydata dans enemyattack
        }
    }
}
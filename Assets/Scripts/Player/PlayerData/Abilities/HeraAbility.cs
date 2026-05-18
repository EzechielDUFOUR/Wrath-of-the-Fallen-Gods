using UnityEngine;
using System.Collections;
using System.Collections.Generic;

[CreateAssetMenu(fileName = "HeraAbility", menuName = "Scriptable Objects/Abilities/HeraAbility")]
public class HeraAbility : DivinityAbility
{
    [Header("Link Stats")]
    [SerializeField] private float range = 10f;
    [SerializeField] private float damagePerSecond = 10f;
    [SerializeField] private float tickRate = 0.5f; // Les dégâts et les soins sont appliqués chaque tick

    [Header("Visuals")]
    [SerializeField] private Material lineMaterial;
    [SerializeField] private float lineWidth = 0.1f;
    [SerializeField] private Color lineColor = Color.magenta;

    public override IEnumerator UseAbility(MonoBehaviour runner)
    {
        PlayerSetup player = GameManager.Instance.player;
        if (player == null) yield break;

        // 1. Détection des cibles dans le rayon
        float radius = PlayerData.Instance.coefAttackRange * range;
        Collider[] results = new Collider[128];

        Vector3 origin = player.centerPoint != null ? player.centerPoint.position : player.transform.position;

        PlayerShoot shooter = player.GetComponent<PlayerShoot>();
        int hitCount = 0;
        
        if (shooter != null)
        {
            hitCount = Physics.OverlapSphereNonAlloc(origin, radius, results, shooter.enemyLayer);
        }
        else
        {
            // Fallback si pas de shooter
            hitCount = Physics.OverlapSphereNonAlloc(origin, radius, results);
        }

        List<EnemyHealth> linkedEnemies = new List<EnemyHealth>();
        List<BossHealth> linkedBosses = new List<BossHealth>();
        for (int i = 0; i < hitCount; i++)
        {
            Collider c = results[i];
            if (c == null) continue;

            EnemyHealth enemy = c.GetComponentInParent<EnemyHealth>();
            BossHealth boss = c.GetComponentInParent<BossHealth>();

            if (enemy != null && !linkedEnemies.Contains(enemy)) linkedEnemies.Add(enemy);
            if (boss != null && !linkedBosses.Contains(boss)) linkedBosses.Add(boss);
        }

        // Si aucun ennemi proche, on arrête
        if (linkedEnemies.Count == 0 && linkedBosses.Count == 0) yield break;

        // 2. Initialisation des visuels (Rayons de lumière)
        List<LineRenderer> enemyLines = new List<LineRenderer>();
        List<LineRenderer> bossLines = new List<LineRenderer>();
        GameObject container = new GameObject("HeraLinks_Container");
        
        foreach(var enemy in linkedEnemies)
        {
            GameObject lineObj = new GameObject($"Link_{enemy.name}");
            lineObj.transform.SetParent(container.transform);
            LineRenderer lr = lineObj.AddComponent<LineRenderer>();
            
            lr.startWidth = lineWidth;
            lr.endWidth = lineWidth;
            if (lineMaterial != null) lr.material = lineMaterial;
            lr.startColor = lineColor;
            lr.endColor = lineColor;
            
            // Pour avoir une texture qui se répète ou de la couleur unie
            lr.positionCount = 2;
            lr.useWorldSpace = true;
            enemyLines.Add(lr);
        }

        foreach (var boss in linkedBosses)
        {
            GameObject lineObj = new GameObject($"Link_Boss_{boss.name}");
            lineObj.transform.SetParent(container.transform);
            LineRenderer lr = lineObj.AddComponent<LineRenderer>();
            lr.startWidth = lineWidth; lr.endWidth = lineWidth;
            if (lineMaterial != null) lr.material = lineMaterial;
            lr.startColor = lineColor; lr.endColor = lineColor;
            lr.positionCount = 2; lr.useWorldSpace = true;
            bossLines.Add(lr);
        }

        float elapsed = 0f;
        float tickTimer = 0f;

        // 3. Boucle principale de la capacité sur la durée (duration)
        while (elapsed < duration * PlayerData.Instance.coefDuration)
        {
            elapsed += Time.deltaTime;
            tickTimer += Time.deltaTime;

            bool doTick = tickTimer >= tickRate;
            if (doTick) tickTimer = 0f;

            for (int i = linkedEnemies.Count - 1; i >= 0; i--)
            {
                EnemyHealth enemy = linkedEnemies[i];
                LineRenderer lr = enemyLines[i];

                // Si l'ennemi est mort ou détruit entre temps
                if (enemy == null || enemy.currentHealth <= 0)
                {
                    linkedEnemies.RemoveAt(i);
                    Object.Destroy(lr.gameObject);
                    enemyLines.RemoveAt(i);
                    continue; // On passe au suivant
                }

                // 3a. Mise à jour visuelle des positions du rayon
                Vector3 playerPos = player.centerPoint != null ? player.centerPoint.position : player.transform.position;
                Vector3 enemyPos = enemy.center != null ? enemy.center.position : enemy.transform.position;
                
                lr.SetPosition(0, playerPos);
                lr.SetPosition(1, enemyPos);

                // 3b. Application des effets chaque Tick (dégâts et soins)
                if (doTick)
                {
                    float dealtDamage = damagePerSecond * tickRate * PlayerData.Instance.coefDamage;
                    enemy.TakeDamageFromPlayer(dealtDamage, false);
                    
                    if (PlayerHealth.Instance != null) {
                        // Le soin correspond à 50% (0.5) des dégâts infligés par Héra
                        float healAmount = dealtDamage * 0.5f; 
                        PlayerHealth.Instance.Heal(healAmount);
                    }
                }
            }

            for (int i = linkedBosses.Count - 1; i >= 0; i--)
            {
                BossHealth boss = linkedBosses[i];
                LineRenderer lr = bossLines[i];

                if (boss == null || boss.currentHealth <= 0)
                {
                    linkedBosses.RemoveAt(i);
                    Object.Destroy(lr.gameObject);
                    bossLines.RemoveAt(i);
                    continue;
                }

                Vector3 playerPos = player.centerPoint != null ? player.centerPoint.position : player.transform.position;
                Vector3 bossPos = boss.center != null ? boss.center.position : boss.transform.position;
                lr.SetPosition(0, playerPos);
                lr.SetPosition(1, bossPos);

                if (doTick)
                {
                    float dealtDamage = damagePerSecond * tickRate * PlayerData.Instance.coefDamage;
                    boss.TakeDamageFromPlayer(dealtDamage, false);
                    if (PlayerHealth.Instance != null) PlayerHealth.Instance.Heal(dealtDamage * 0.5f);
                }
            }

            // Si tout le monde est mort avant la fin du temps, on arrête
            if (linkedEnemies.Count == 0)
            {
                break;
            }

            yield return null; // Attendre la prochaine frame
        }

        // 4. Nettoyage des rayons à la fin de la durée
        if (container != null)
        {
            Object.Destroy(container);
        }
    }
}

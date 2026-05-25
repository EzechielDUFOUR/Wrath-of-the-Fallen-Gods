using UnityEngine;
using System.Collections.Generic;

public enum WeaponType
{
    RANGE,
    CONTACT
}

public enum WeaponDifficulty
{
    Easy,
    Medium,
    Hard
}

[CreateAssetMenu(fileName = "WeaponData", menuName = "Scriptable Objects/Data/WeaponData")]

public abstract class WeaponData : ScriptableObject
{
    public string weaponName;
    [Header("Info")]
    public WeaponDifficulty weaponDifficulty = WeaponDifficulty.Medium;
    [Header("Description")]
    [TextArea(5, 15)]
    public string weaponDescription;
    //public WeaponType weaponType;

    [Header("Combat")]
    public float attackDamage;
    public float attackSpeed;
    public float attackRange;

    public LayerMask enemyLayer;

    public Transform projectileParent;

    public abstract bool Attack();
    // public float attackRange;
    // public float projectileSpeed;

    //[Header("Projectile")]
    //public GameObject projectilePrefab;

    public List<Transform> FindClosestEnemies(float range, Transform center, int enemiesAmount)
    {
        // On doit identifier l'ennemi le plus proche, ce sera la target.
        // Pour cela on crée une sphère autour du joueur de rayon attackRange
        Collider[] hits = Physics.OverlapSphere(center.position, range, enemyLayer); // Collider[] renvoie un tableau de tous les éléments qui rentrent en collision avec la sphere (sachant le layermask)
        
        // Il faudrait prévoir la mort de l'ennemi pour éviter de tirer inutilement
        // Pour cela on implémente un système de ReservedDamge ; si le joueur a tiré suffisamment de projectiles pour que l'ennemi soit tué, 
        // alors celui-ci deviendra untargetable et empêchera de gaspiller des DPS

        List<Transform> ClosestEnemies = new List<Transform>();

        if (enemiesAmount >= hits.Length)
        {
            foreach(Collider c in hits)
            { 
                EnemyHealth enemyHealthScript = c.GetComponent<EnemyHealth>();
                if (enemyHealthScript != null && enemyHealthScript.IsTargetable())
                    ClosestEnemies.Add(c.transform);
                BossHealth bossHealthScript = c.GetComponent<BossHealth>();
                if(bossHealthScript != null && bossHealthScript.IsTargetable())
                    ClosestEnemies.Add(c.transform);
            }
        }
        else
        {
            for (int i=0; i<enemiesAmount; i++)
            {
                float closestDist = float.MaxValue;
                Transform closestEnemy = null;

                foreach(Collider c in hits)
                {
                    EnemyHealth enemyHealthScript = c.GetComponent<EnemyHealth>();
                    BossHealth bossHealthScript = c.GetComponent<BossHealth>();
                    
                    if(enemyHealthScript != null)
                    {
                        float distSqr = (c.transform.position - center.position).sqrMagnitude; // On utilise les distances au carré pour éviter les racines et optimiser le code
                        if(distSqr < closestDist && enemyHealthScript.IsTargetable()) 
                        {
                            if (!ClosestEnemies.Contains(c.transform)){
                                closestDist = distSqr;
                                closestEnemy = c.transform;
                            }
                        }
                    }
                    if(bossHealthScript != null)
                    {
                        float distSqr = (c.transform.position - center.position).sqrMagnitude;
                        if(distSqr < closestDist && bossHealthScript.IsTargetable()) 
                        {
                            if (!ClosestEnemies.Contains(c.transform)){
                                closestDist = distSqr;
                                closestEnemy = c.transform;
                            }
                        }
                    }
                }
                if (closestEnemy != null) ClosestEnemies.Add(closestEnemy);
            }
        }
        ClosestEnemies.Sort((a, b) => (a.position - center.position).sqrMagnitude.CompareTo((b.position - center.position).sqrMagnitude));
        return ClosestEnemies;
    }
}
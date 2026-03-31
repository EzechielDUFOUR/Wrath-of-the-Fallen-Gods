using UnityEngine;
using System.Collections.Generic;

// PlayerShoot s'occupe de l'instanciation des balles au bon timing. Il décide de quand et vers qui tirer.

public class PlayerShoot : MonoBehaviour
{

public Transform player;
public Transform projectileParent;
public LayerMask enemyLayer;
public WeaponData equippedWeapon;
private float weaponTimer;
[SerializeField] private Transform center;


    void Start()
    {
        equippedWeapon = WeaponManager.Instance.equippedWeapon;
        weaponTimer = 0f;
    }

    void Update()
    { 
        if(equippedWeapon == null)
            return;

        weaponTimer += Time.deltaTime;

        float interval = 1f / (equippedWeapon.attackSpeed * PlayerData.Instance.coefAttackSpeed);

        if(weaponTimer >= interval){

            // On détermine la cible la plus proche

            // List<Transform> target = FindClosestEnemy(equippedWeapon.attackRange * PlayerData.Instance.coefAttackRange, player, (int)(PlayerData.Instance.amount * PlayerData.Instance.coefAmount));

            // if(target.Count != 0)
            // {
            //     foreach(Transform t in target)
            //     {
            //         Shoot(t, equippedWeapon);
            //     }
            //     weaponTimer = 0f;
            // }
        
            equippedWeapon.Attack();
            weaponTimer = 0f;
        }
    }


    // public List<Transform> FindClosestEnemy(float range, Transform center, int enemiesAmount)
    // {
    //     // On doit identifier l'ennemi le plus proche, ce sera la target.
    //     // Pour cela on crée une sphère autour du joueur de rayon attackRange
    //     Collider[] hits = Physics.OverlapSphere(center.position, range, enemyLayer); // Collider[] renvoie un tableau de tous les éléments qui rentrent en collision avec la sphere (sachant le layermask)
        
    //     // Il faudrait prévoir la mort de l'ennemi pour éviter de tirer inutilement
    //     // Pour cela on implémente un système de ReservedDamge ; si le joueur a tiré suffisamment de projectiles pour que l'ennemi soit tué, 
    //     // alors celui-ci deviendra untargetable et empêchera de gaspiller des DPS

    //     List<Transform> ClosestEnemies = new List<Transform>();

    //     if (enemiesAmount >= hits.Length)
    //     {
    //         foreach(Collider c in hits)
    //         { 
    //             EnemyHealth enemyHealthScript = c.GetComponent<EnemyHealth>();
    //             if (enemyHealthScript != null && enemyHealthScript.IsTargetable())
    //                 ClosestEnemies.Add(c.transform);
    //         }
    //     }
    //     else
    //     {
    //         for (int i=0; i<enemiesAmount; i++)
    //         {
    //             float closestDist = float.MaxValue;
    //             Transform closestEnemy = null;

    //             foreach(Collider c in hits)
    //             {
    //                 EnemyHealth enemyHealthScript = c.GetComponent<EnemyHealth>();
                    
    //                 if(enemyHealthScript != null)
    //                 {
    //                     float distSqr = (c.transform.position - center.position).sqrMagnitude; // On utilise les distances au carré pour éviter les racines et optimiser le code
    //                     if(distSqr < closestDist && enemyHealthScript.IsTargetable()) 
    //                     {
    //                         if (!ClosestEnemies.Contains(c.transform)){
    //                             closestDist = distSqr;
    //                             closestEnemy = c.transform;
    //                         }
    //                     }
    //                 }
    //             }
    //             if (closestEnemy != null) ClosestEnemies.Add(closestEnemy);
    //         }
            
    //     }
    //     return ClosestEnemies;
    // }

    //     void Shoot(Transform target, WeaponData currentWeapon)
    // {
    //     if (target == null) return;
    //     Vector3 spawnPos = center.position;
    //     GameObject projectileGO = Instantiate(currentWeapon.projectilePrefab, spawnPos, Quaternion.identity, projectileParent); // On instancie le projectile à la position du joueur
       
    //     // On définit toutes les variables au projectileGO qu'on vient d'instancier
    //     Projectile projectileScript = projectileGO.GetComponent<Projectile>(); // return le script attaché au GO Projectile.
    //     if(projectileScript == null) return;

    //     EnemyHealth enemyHealthScript = target.GetComponent<EnemyHealth>();
    //     projectileScript.target = target;
    //     projectileScript.speed = currentWeapon.projectileSpeed * PlayerData.Instance.coefAttackSpeed;
    //     projectileScript.damage = currentWeapon.attackDamage * PlayerData.Instance.coefDamage;
    //     projectileScript.attackRange = currentWeapon.attackRange;
    //     projectileScript.playerShoot = this;
        
    //     if ( Random.Range(0f, 100) <= PlayerData.Instance.critRate * PlayerData.Instance.coefCritRate * 100)
    //     {
    //         projectileScript.damage *= PlayerData.Instance.critDamage * PlayerData.Instance.coefCritDamage;
    //     }

    //     // On réserve les dégâts pour ne plus rendre la cible targettable si le nombre de projectiles est suffisant pour tuer
    //     enemyHealthScript.RegisterProjectile(projectileScript, currentWeapon.attackDamage * PlayerData.Instance.coefDamage); 

    //     // Ce système de reservedamage sera à reconsidérer lors de l'ajout d'effet de brulûres /
    //     // de dégâts de zone. Actuellement la logique du code est correcte, mais dans les faits : 
    //     // Le sniper ramasse miette le minigun : on a l'impression que des balles sont tirées 
    //     // en trop mais c'est parce que les balles de sniper dépassent celles du minigun.
    // }
}
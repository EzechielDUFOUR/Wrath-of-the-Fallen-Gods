using System.Collections.Generic;
using UnityEngine;

// PlayerShoot s'occupe de l'instanciation des balles au bon timing. Il décide de quand et vers qui tirer.

public class PlayerShoot : MonoBehaviour
{

public Transform player;
public Transform bulletParent;
public LayerMask enemyLayer;
public List<WeaponData> equippedWeapons;
private List<float> weaponTimers;


    void Start()
    {
        equippedWeapons = WeaponManager.Instance.equippedWeapons;
        weaponTimers = new List<float>();
        for(int i = 0; i < equippedWeapons.Count; i++)
        {
            weaponTimers.Add(0f); // On initialise tous les timers à 0;
        }
    }

    void Update()
    { 

        if(equippedWeapons.Count == 0)
            return;

        // On détermine l'arme avec la plus grande portée

        float maxRange = 0f;
        foreach(var weapon in equippedWeapons)
        {
            if(weapon.attackRange > maxRange)
            {
                maxRange = weapon.attackRange;
            }
        }

        // On détermine la cible la plus proche

        Transform target = FindClosestEnemy(maxRange, player);

        // Pour chaque arme, tirer si la cible est dans l'attackRange

        for(int i = 0; i < equippedWeapons.Count; i++)
        {
            weaponTimers[i] += Time.deltaTime;

            if(weaponTimers[i] < equippedWeapons[i].attackSpeed)
            continue;

            if(target != null)
            {
                float dist = (target.position - transform.position).sqrMagnitude; // distance au carré
                if(dist <= equippedWeapons[i].attackRange * equippedWeapons[i].attackRange) // on compare avec la distance au carré
                {
                    Shoot(target, equippedWeapons[i]);
                    weaponTimers[i] = 0f;
                }
            }
        }
    }


    public Transform FindClosestEnemy(float range, Transform center)
    {
        // On doit identifier l'ennemi le plus proche, ce sera la target.
        // Pour cela on crée une sphère autour du joueur de rayon attackRange
        Collider[] hits = Physics.OverlapSphere(center.position, range, enemyLayer); // Collider[] renvoie un tableau de tous les éléments qui rentrent en collision avec la sphere (sachant le layermask)
        
        float closestDist = float.MaxValue;
        Transform closestEnemy = null;
        
        // Il faudrait prévoir la mort de l'ennemi pour éviter de tirer inutilement
        // Pour cela on implémente un système de ReservedDamge ; si le joueur a tiré suffisamment de bullets pour que l'ennemi soit tué, 
        // alors celui-ci deviendra untargetable et empêchera de gaspiller des DPS

        foreach(Collider c in hits)
        {
            EnemyHealth enemyHealthScript = c.GetComponent<EnemyHealth>();
            
            if(enemyHealthScript != null)
            {
                float distSqr = (c.transform.position - player.position).sqrMagnitude; // On utilise les distances au carré pour éviter les racines et optimiser le code
                if(distSqr < closestDist) 
                {
                    closestDist = distSqr;
                    closestEnemy = c.transform;
                }
            }

        }

        return closestEnemy;

    }

        void Shoot(Transform target, WeaponData currentWeapon)
    {
        Vector3 spawnPos = transform.position;
        GameObject bulletGO = Instantiate(currentWeapon.bulletPrefab, spawnPos, Quaternion.identity, bulletParent); // On instancie le bullet à la position du joueur
       
        // On définit toutes les variables au bulletGO qu'on vient d'instancier
        Bullet bulletScript = bulletGO.GetComponent<Bullet>(); // return le script attaché au GO Bullet.
        if(bulletScript == null) return;

        // EnemyHealth enemyHealthScript = target.GetComponent<EnemyHealth>();
        bulletScript.target = target;
        bulletScript.speed = currentWeapon.bulletSpeed;
        bulletScript.damage = currentWeapon.attackDamage;
        bulletScript.attackRange = currentWeapon.attackRange;
        bulletScript.playerShoot = this;
    }
}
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

      

        // Pour chaque arme, tirer si la cible est dans l'attackRange

        for(int i = 0; i < equippedWeapons.Count; i++)
        {
            weaponTimers[i] += Time.deltaTime;

            float interval = 1f / (equippedWeapons[i].attackSpeed * PlayerData.Instance.coefAttackSpeed);

            if(weaponTimers[i] < interval)
            continue;

              // On détermine la cible la plus proche

            Transform target = FindClosestEnemy(equippedWeapons[i].attackRange, player);

            if(target != null)
            {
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
                if(distSqr < closestDist && enemyHealthScript.IsTargetable()) 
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

        EnemyHealth enemyHealthScript = target.GetComponent<EnemyHealth>();
        bulletScript.target = target;
        bulletScript.speed = currentWeapon.bulletSpeed * PlayerData.Instance.coefAttackSpeed;
        bulletScript.damage = currentWeapon.attackDamage * PlayerData.Instance.coefDamage;
        bulletScript.attackRange = currentWeapon.attackRange;
        bulletScript.playerShoot = this;
        
        // On réserve les dégâts pour ne plus rendre la cible targettable si le nombre de bullets est suffisant pour tuer
        enemyHealthScript.RegisterBullet(bulletScript, currentWeapon.attackDamage * PlayerData.Instance.coefDamage); 

        // Ce système de reservedamage sera à reconsidérer lors de l'ajout d'effet de brulûres /
        // de dégâts de zone. Actuellement la logique du code est correcte, mais dans les faits : 
        // Le sniper ramasse miette le minigun : on a l'impression que des balles sont tirées 
        // en trop mais c'est parce que les balles de sniper dépassent celles du minigun.
    }
}
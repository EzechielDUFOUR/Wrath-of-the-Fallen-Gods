using UnityEngine;

// PlayerShoot s'occupe de l'instanciation des balles au bon timing. Il décide de quand et vers qui tirer.

public class PlayerShoot : MonoBehaviour
{

public Transform player;
public GameObject bulletPrefab;
public Transform bulletParent;
public LayerMask enemyLayer;
public WeaponData currentWeapon;

private float timer;


    void Start()
    {
        timer = 0f;
    }

    void Update()
    {
        timer += Time.deltaTime;
        if(timer < currentWeapon.attackSpeed)
        {
            return;
        }

        Transform target = FindClosestEnemy();
        if(target != null)
        {
            Shoot(target);
            timer = 0f;
        }
    }


    Transform FindClosestEnemy()
    {
        // On doit identifier l'ennemi le plus proche, ce sera la target.
        // Pour cela on crée une sphère autour du joueur de rayon attackRange
        Collider[] hits = Physics.OverlapSphere(player.position, currentWeapon.attackRange, enemyLayer); // Collider[] renvoie un tableau de tous les éléments qui rentrent en collision avec la sphere (sachant le layermask)
        
        float closestDist = float.MaxValue;
        Transform closestEnemy = null;
        
        // Il faudrait prévoir la mort de l'ennemi pour éviter de tirer inutilement
        // Pour cela on implémente un système de ReservedDamge ; si le joueur a tiré suffisamment de bullets pour que l'ennemi soit tué, 
        // alors celui-ci deviendra untargetable et empêchera de gaspiller des DPS

        foreach(Collider c in hits)
        {
            EnemyHealth enemyHealthScript = c.GetComponent<EnemyHealth>();
            
            if(enemyHealthScript != null && enemyHealthScript.IsTargetable())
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

        void Shoot(Transform target)
    {
        Vector3 spawnPos = transform.position;
        GameObject bulletGO = Instantiate(bulletPrefab, spawnPos, Quaternion.identity, bulletParent); // On instancie le bullet à la position du joueur
       
        // On définit toutes les variables au bulletGO qu'on vient d'instancier
        Bullet bulletScript = bulletGO.GetComponent<Bullet>(); // return le script attaché au GO Bullet.
        if(bulletScript == null) return;

        EnemyHealth enemyHealthScript = target.GetComponent<EnemyHealth>();
        bulletScript.target = target;
        bulletScript.speed = currentWeapon.bulletSpeed;
        bulletScript.damage = currentWeapon.attackDamage;
        
        enemyHealthScript.ReserveDamage(currentWeapon.attackDamage); // On réserve les dégâts pour ne plus rendre la cible targettable si le nombre de bullets est suffisant pour tuer
        
    }
}


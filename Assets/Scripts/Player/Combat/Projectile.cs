using UnityEngine;

public class Projectile : MonoBehaviour
{
    public Transform target;
    public float speed, damage, attackRange, retargetRange = .3f;
    public PlayerShoot playerShoot;

    private bool reserveCleared = false;
    private EnemyHealth initialTargetHealth;
    private Transform initialTarget;
    private Vector3 startPos, dir;
    private float retargetCooldown = .1f, retargetTimer = 0f;

    // Si la target meurt, le projectile va chercher à se retarget très proche de lui. S'il ne peut pas il va tout droit 
    // jusqu'à soit se retarget, soit dépasser l'attackrange et se destroy.
    void Start()
    {
        startPos = transform.position;
        initialTarget = target;
        if(target != null)
        {
            initialTargetHealth = target.GetComponent<EnemyHealth>();
            dir = (target.position - transform.position).normalized;
        }
        else
        {
            dir = transform.forward;
        }
    }

    void Update()
    {
        transform.rotation = Quaternion.LookRotation(dir); // crée un quaternion qui oriente l'objet pour qu'il regarde dans sa direciton
                
        if((startPos - transform.position).sqrMagnitude > attackRange*attackRange)
            {
                Destroy(gameObject);
            }

        if(target != null)
        {
            dir = (target.position - transform.position).normalized; 
        }

        else
        {
            // On retarget toutes les .1f
            retargetTimer += Time.deltaTime;
            if(retargetTimer >= retargetCooldown)
            {
                retargetTimer = 0f;
                Transform newTarget = playerShoot.FindClosestEnemy(retargetRange, transform);
                if(newTarget != null)
                {
                    target = newTarget;
                    dir = (target.position - transform.position).normalized;
                }
            }
        }
        transform.position += dir * speed * Time.deltaTime;

    }



    private void OnTriggerEnter(Collider other)  // Fonctionne avec un collider ayant l'option isTrigger activée. Utiliser OnCollisionEnter n'aurait pas nécessité isTrigger mais bien d'avoir un rigidBody, ce qu'on va éviter par souci d'optimisation
    {
        if (other.CompareTag("Enemy")) // Ou si on heurte un mur... à ajouter)
        {
            EnemyHealth enemyHealth = other.GetComponent<EnemyHealth>(); // On utilise la méthode TakeDamage issue de EnemyHealth pour toucher l'ennemi
            if(enemyHealth != null)
            {
                enemyHealth.TakeDamage(damage);
                // if (PlayerData.Instance.hasFireBuff)
                // {
                //     EnemyStatusManager status = other.GetComponent<EnemyStatusManager>();
                //     if(status != null)
                //         status.ApplyStatus(EffectType.Burn, 5f, 10f, 1f, EffectCategory.Tick);
                // }
            }
            if(!reserveCleared && initialTargetHealth != null)
            {
                initialTargetHealth.UnRegisterProjectile(this, damage);
                reserveCleared = true;
            }
            Destroy(gameObject);
        }
        
        // Si le boulet heurte l'environnement on détruit le boulet
        if (other.gameObject.layer == LayerMask.NameToLayer("Environment"))
        {
            if(!reserveCleared && initialTargetHealth != null)
            {
                initialTargetHealth.UnRegisterProjectile(this, damage);
                reserveCleared = true;
            }
            Destroy(gameObject);

        }
    }

    public void ClearInitialTarget()
    {
        reserveCleared = true;
        initialTarget = null;
        initialTargetHealth = null;
        target = null;
    }

    void OnDestroy()
    {
        // Si la target est détruite, on retire les dégâts réservés.
        if(initialTarget != null && !reserveCleared)
        {
            initialTargetHealth.UnRegisterProjectile(this, damage);
        }
    }

}
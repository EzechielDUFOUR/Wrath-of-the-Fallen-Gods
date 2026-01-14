using UnityEngine;

public class Bullet : MonoBehaviour
{
    public Transform target;
    public float speed, damage, attackRange, retargetRange = .3f;
    public PlayerShoot playerShoot;

    private Vector3 startPos, dir;
    private float retargetCooldown = .1f, retargetTimer = 0f;

    // Si la target meurt, le bullet va chercher à se retarget très proche de lui. S'il ne peut pas il va tout droit 
    // jusqu'à soit se retarget, soit dépasser l'attackrange et se destroy.
    void Start()
    {
        startPos = transform.position;
        if(target != null)
        {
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
            }
            Destroy(gameObject);
        }
    }

}
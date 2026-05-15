using UnityEngine;

public class SwordSlash : Projectile
{
    private Vector3 startPos, dir;
    [SerializeField] private float bleedingPercentage = .05f;

    void Start()
    {
        if (sourceWeapon is Sword sword)
        {
            bleedingPercentage += sword.bleedingBonus;
        }
        startPos = transform.position;

        if (target != null)
        {
            dir = target.position - transform.position;
        }
        else
        {
            dir = transform.forward;
        }

        dir.y = 0f;
        if (dir.sqrMagnitude < 0.0001f)
        {
            dir = Vector3.forward;
        }

        dir.Normalize();
        transform.rotation = Quaternion.LookRotation(dir, Vector3.up);
    }

    void Update()
    {
        if((startPos - transform.position).sqrMagnitude > PlayerData.Instance.coefAttackRange * PlayerData.Instance.coefAttackRange * attackRange*attackRange)
        {
            Destroy(gameObject);
            return;
        }
        transform.position += dir * speed * PlayerData.Instance.coefProjectileSpeed * Time.deltaTime;
    }

    private void OnTriggerEnter(Collider other)  // Fonctionne avec un collider ayant l'option isTrigger activée. Utiliser OnCollisionEnter n'aurait pas nécessité isTrigger mais bien d'avoir un rigidBody, ce qu'on va éviter par souci d'optimisation
    {
        if (other.CompareTag("Enemy"))
        {
            EnemyHealth enemyHealth = other.GetComponent<EnemyHealth>(); // On utilise la méthode TakeDamage issue de EnemyHealth pour toucher l'ennemi
            BossHealth bossHealth = other.GetComponent<BossHealth>();
            if(enemyHealth != null)
            {
                enemyHealth.TakeDamageFromPlayer(damage, isCritical);
                enemyHealth.StartBleeding(damage*bleedingPercentage);
            }
            else if(bossHealth != null)
            {
                bossHealth.TakeDamageFromPlayer(damage, isCritical);
                bossHealth.StartBleeding(damage*bleedingPercentage);
            }

        }
        
        if (other.gameObject.layer == LayerMask.NameToLayer("Environment") || other.gameObject.layer == LayerMask.NameToLayer("Interactable"))
        {
            Destroy(gameObject);
        }
    }

    public float GetBleedingPercentage() => bleedingPercentage;
}
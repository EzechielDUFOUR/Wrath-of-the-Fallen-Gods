using UnityEngine;

public class GroundSlash : Projectile
{
    [SerializeField] private Vector3 visualRotationOffsetEuler = Vector3.zero;

    private Vector3 startPos, dir;

    void Start()
    {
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
        transform.rotation = Quaternion.LookRotation(dir, Vector3.up) * Quaternion.Euler(visualRotationOffsetEuler);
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
            if(enemyHealth != null)
            {
                enemyHealth.TakeDamage(damage, isCritical);
            }
        }
        
        // Si le boulet heurte l'environnement on détruit le boulet
        if (other.gameObject.layer == LayerMask.NameToLayer("Environment") || other.gameObject.layer == LayerMask.NameToLayer("Interactable"))
        {
            Destroy(gameObject);
        }
    }
}
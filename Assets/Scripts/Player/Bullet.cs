using UnityEngine;

public class Bullet : MonoBehaviour
{
    public Transform target;
    public float speed, damage;
    void Start()
    {
    }

    void Update()
    {
        if(target != null)
        {
            Vector3 dir = (target.position - transform.position).normalized; 
            transform.position += dir * speed * Time.deltaTime;
        }

        else
        {
            Destroy(gameObject);
        }
    }

    private void OnTriggerEnter(Collider other)  // Fonctionne avec un collider ayant l'option isTrigger activée. Utiliser OnCollisionEnter n'aurait pas nécessité isTrigger mais bien d'avoir un rigidBody, ce qu'on va éviter par souci d'optimisation
    {
        if (other.CompareTag("Enemy") && other.transform == target) // Ou si on heure un mur... à ajouter)
        {
            EnemyHealth enemyHealth = other.GetComponent<EnemyHealth>(); // On utilise la méthode TakeDamage issue de EnemyHealth pour toucher l'ennemi
            if(enemyHealth != null)
            {
                enemyHealth.TakeDamage(damage);
                enemyHealth.ReserveDamage(-damage);
            }
            Destroy(gameObject);
        }
    }

}
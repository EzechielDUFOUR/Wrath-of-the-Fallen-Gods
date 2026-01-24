using UnityEngine;

public class EnemyAttack : MonoBehaviour
{
    public EnemyData enemyData;
    private float attackTimer = 0f;
    [SerializeField] private float attackCooldown = 0.5f;
    private PlayerHealth playerInRange = null;

    void Update()
    {
        attackTimer += Time.deltaTime;

        // Si un joueur est dans la zone d'attaque
        if (playerInRange != null && !playerInRange.isInvincible && attackTimer >= attackCooldown)
        {
            Attack(playerInRange);
        }
    }

    void Attack(PlayerHealth player)
    {
        player.TakeDamage(enemyData.enemyDamage);
        attackTimer = 0f;
        Debug.Log("Attacking player");
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            playerInRange = other.GetComponent<PlayerHealth>();
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            playerInRange = null;
        }
    }
}

// On gère les joueurs qui sont entrés et restent collés à l'ennemi pour les hit
// Si on utilise uniquement ontriggerenter on va juste hit une fois
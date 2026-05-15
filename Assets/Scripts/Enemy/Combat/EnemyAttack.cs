using UnityEngine;

public class EnemyAttack : MonoBehaviour
{
    public EnemyData enemyData;
    public BossData bossData;
    private float attackTimer = 0f;
    [SerializeField] private float attackCooldown = 0.5f;
    private PlayerHealth playerInRange = null;

    void Update()
    {
        attackTimer += Time.deltaTime;

        if(playerInRange == null) return;
        // Si un joueur est dans la zone d'attaque
        if (attackTimer >= attackCooldown)
        {
            Attack(playerInRange);
        }
    }

    void Attack(PlayerHealth player)
    {
        if(enemyData != null) player.TakeDamage(enemyData.enemyDamage, transform);
        else if(bossData != null) player.TakeDamage(bossData.enemyDamage, transform);
        attackTimer = 0f;
    }

    private void OnTriggerEnter(Collider other)
    {
        PlayerHealth player = other.GetComponentInParent<PlayerHealth>();
        if (player != null) playerInRange = player;
    }

    private void OnTriggerStay(Collider other)
    {
        if (playerInRange != null) return;

        PlayerHealth player = other.GetComponentInParent<PlayerHealth>();
        if (player != null) playerInRange = player;
    }

    private void OnTriggerExit(Collider other)
    {
        PlayerHealth player = other.GetComponentInParent<PlayerHealth>();
        if (player != null && player == playerInRange)
        {
            playerInRange = null;
        }
    }
}

// On gère les joueurs qui sont entrés et restent collés à l'ennemi pour les hit
// Si on utilise uniquement ontriggerenter on va juste hit une fois
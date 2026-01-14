using UnityEngine;

public class EnemyHealth : MonoBehaviour
{
    [SerializeField] public float maxHealth = 3f, currentHealth, reservedDamage; // reservedDamage prend en compte les damage qui SERONT appliqués à l'ennemi
    public EnemyData enemyType;
    void Start()
    {
        currentHealth = enemyType.enemyMaxHealth;
    }

    void Update()
    {
        if(currentHealth <= 0)
        {
            Destroy(gameObject); // mort, pourra être remplacé par autre chose, drop de pièce / xp
        }
    }

    public void TakeDamage(float damage)
    {
        currentHealth -= damage;
        
    }

    // public bool IsTargetable()
    // {
    //     if((currentHealth - reservedDamage) > 0)
    //     {
    //         return true;
    //     }
    //     else
    //     {
    //         return false;
    //     }
    // }

    // public void ReserveDamage(float amount)
    // {
    //     reservedDamage += amount;
    // }
}

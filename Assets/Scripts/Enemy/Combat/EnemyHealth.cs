using UnityEngine;
using System;
using System.Collections.Generic;

public class EnemyHealth : MonoBehaviour
{
    public float maxHealth, currentHealth, reservedDamage; // reservedDamage prend en compte les damage qui SERONT appliqués à l'ennemi
    public static event Action OnEnemyDied;
    public EnemyData enemyType;
    public DropTable dropTable; // droptable spécifique au mob ? 
    public Transform lootParent;
    public LayerMask groundMask;
    private List<Projectile> targettingProjectiles = new List<Projectile>();
    void Awake()
    {
        currentHealth = enemyType.enemyMaxHealth;
        maxHealth = enemyType.enemyMaxHealth;
    }

    void Update()
    {
        if(currentHealth <= 0.1)
        {
            Die();
        }
    }

    void Die()
    {
        foreach(Projectile projectile in targettingProjectiles)
        {
            if(projectile != null)
            {
                projectile.ClearInitialTarget();
            }
        }
        targettingProjectiles.Clear();
        dropTable.Roll(); // loots

        LootManager.Instance.InstantiateLoot(dropTable, lootParent, transform);

        OnEnemyDied?.Invoke();
        // On invoke l'event OnEnemyDied lors de la mort de l'ennemi.
        // Dans KillCounter.cs on a abonné IncrementCounter qui se fait donc trigger par l'event.
        // Résultat : le compteur de kills est incrémenté

        Destroy(gameObject);
    }
    
    public void TakeDamage(float damage)
    {
        currentHealth = Mathf.Max(0, currentHealth-damage);
    }

    public bool IsTargetable()
    {
        return (currentHealth - reservedDamage) > 0;
    }
    
    public void RegisterProjectile(Projectile projectile, float damage)
    {
        targettingProjectiles.Add(projectile);
        reservedDamage += damage;
    }

    public void UnRegisterProjectile(Projectile projectile, float damage)
    {
        targettingProjectiles.Remove(projectile);
        reservedDamage -= damage;
    }

}


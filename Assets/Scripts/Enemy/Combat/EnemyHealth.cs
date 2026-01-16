using System.Collections.Generic;
using UnityEngine;

public class EnemyHealth : MonoBehaviour
{
    [SerializeField] public float maxHealth = 3f, currentHealth, reservedDamage; // reservedDamage prend en compte les damage qui SERONT appliqués à l'ennemi
    public EnemyData enemyType;
    private List<Bullet> targettingBullets = new List<Bullet>();
    void Start()
    {
        currentHealth = enemyType.enemyMaxHealth;
    }

    void Update()
    {
        if(currentHealth <= 0)
        {
            Die();
        }
    }

    void Die()
    {
        foreach(Bullet bullet in targettingBullets)
        {
            if(bullet != null)
            {
                bullet.ClearInitialTarget();
            }
        }
        targettingBullets.Clear();
        Destroy(gameObject);
    }
    
    public void TakeDamage(float damage)
    {
        currentHealth = Mathf.Max(0, currentHealth-damage);
    }

    public bool IsTargetable()
    {
        if((currentHealth - reservedDamage) > 0)
        {
            return true;
        }
        else
        {
            return false;
        }
    }
    
    public void RegisterBullet(Bullet bullet, float damage)
    {
        targettingBullets.Add(bullet);
        reservedDamage += damage;
    }

    public void UnRegisterBullet(Bullet bullet, float damage)
    {
        targettingBullets.Remove(bullet);
        reservedDamage -= damage;
    }
}

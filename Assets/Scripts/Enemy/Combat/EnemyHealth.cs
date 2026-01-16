using System.Collections.Generic;
using UnityEngine;

public class EnemyHealth : MonoBehaviour
{
    [SerializeField] public float maxHealth = 3f, currentHealth, reservedDamage; // reservedDamage prend en compte les damage qui SERONT appliqués à l'ennemi
    public EnemyData enemyType;
    private List<Bullet> targettingBullets = new List<Bullet>();
    public DropTable dropTable; // droptable spécifique au mob ? 
    public Transform lootParent;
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
        // dropTable.Roll(); // loots

        // for(int i = 0; i < dropTable.dropResult.Count; i++)
        // {
        //     for(int j = 0; i < dropTable.dropResult[i].amount; j++)
        //     {
                
        //         Instantiate(dropTable.dropResult[i].entry.itemRef.prefab, transform.position, Quaternion.identity, lootParent);
        //     }
        // }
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

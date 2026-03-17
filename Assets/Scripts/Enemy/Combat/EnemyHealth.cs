using System.Collections.Generic;
using UnityEngine;

public class EnemyHealth : MonoBehaviour
{
    public float maxHealth, currentHealth, reservedDamage; // reservedDamage prend en compte les damage qui SERONT appliqués à l'ennemi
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

    // private void InstantiateLoot()
    // {
    //     float raycastDistance = 30f;
        
    //     for(int i = 0; i < dropTable.dropResult.Count; i++)
    //     {
    //         for(int j = 0; j < dropTable.dropResult[i].amount; j++)
    //         {
    //             Vector2 randomCircle = Random.insideUnitCircle.normalized * Random.Range(0, lootDropRange);
    //             Vector3 position = transform.position + new Vector3(randomCircle.x, 0f, randomCircle.y);
    //             RaycastHit hit;
    //             if (Physics.Raycast(position + Vector3.up * lootDropRange, Vector3.down, out hit, raycastDistance, groundMask)) // On projette le raycast et on cherche une collision entre celui ci et le terrain
    //             {
    //                 position.y = hit.point.y;
    //             }
    //             GameObject lootObj = Instantiate(dropTable.dropResult[i].entry.itemRef.prefab, position, dropTable.dropResult[i].entry.itemRef.prefab.transform.rotation, lootParent);

    //             // Décale l'objet pour qu'il soit posé sur le sol
    //             lootObj.transform.position += Vector3.up;
    //         }
    //     }
    // }
}


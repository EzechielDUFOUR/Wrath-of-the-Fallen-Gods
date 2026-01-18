using System.Collections.Generic;
using UnityEngine;

public class EnemyHealth : MonoBehaviour
{
    [SerializeField] public float maxHealth = 3f, currentHealth, reservedDamage; // reservedDamage prend en compte les damage qui SERONT appliqués à l'ennemi
    public EnemyData enemyType;
    private List<Bullet> targettingBullets = new List<Bullet>();
    public DropTable dropTable; // droptable spécifique au mob ? 
    public Transform lootParent;
    [SerializeField] private float lootDropRange = 1.5f;
    public LayerMask groundMask;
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
        dropTable.Roll(); // loots

        InstantiateLoot();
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

    private void InstantiateLoot()
    {
        for(int i = 0; i < dropTable.dropResult.Count; i++)
        {
            for(int j = 0; j < dropTable.dropResult[i].amount; j++)
            {
                Vector2 randomCircle = Random.insideUnitCircle.normalized * Random.Range(0, lootDropRange);
                Vector3 position = transform.position + new Vector3(randomCircle.x, 0f, randomCircle.y);
                RaycastHit hit;
                if (Physics.Raycast(position + Vector3.up * lootDropRange, Vector3.down, out hit, 2*lootDropRange, groundMask)) // On projette le raycast et on cherche une collision entre celui ci et le terrain
                {
                    position.y = hit.point.y;
                }
                var lootObj = Instantiate(dropTable.dropResult[i].entry.itemRef.prefab, position, dropTable.dropResult[i].entry.itemRef.prefab.transform.rotation, lootParent);

                // Puis ajuste la position selon la taille réelle
                float yOffset = 0f;
                var lootCollider = lootObj.GetComponent<Collider>();
                if (lootCollider != null)
                    yOffset = lootCollider.bounds.extents.y;
                else
                {
                    var lootRenderer = lootObj.GetComponent<Renderer>();
                    if (lootRenderer != null)
                        yOffset = lootRenderer.bounds.extents.y;
                }
                // Décale l'objet pour qu'il soit posé sur le sol
                lootObj.transform.position += Vector3.up * yOffset;
            }
        }
    }
}


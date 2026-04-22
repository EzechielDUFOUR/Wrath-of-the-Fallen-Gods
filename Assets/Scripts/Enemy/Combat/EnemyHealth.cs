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
    public Transform center;

    [Header("Damage Indicator")]
    [SerializeField] private GameObject indicatorPrefab;
    [SerializeField] private float indicatorOffsetY, indicatorOffsetX;
    public Transform indicatorParent;
    
    private List<Projectile> targettingProjectiles = new List<Projectile>();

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
    
    public void TakeDamage(float damage, bool isCritical = false)
    {
        currentHealth = Mathf.Max(0, currentHealth-damage);
        if(currentHealth <= 0.1) Die();

        ShowIndicator(damage, isCritical);
    }

    private void ShowIndicator(float damage, bool isCritical)
    {
        Vector3 indicatorPos = center.position + Camera.main.transform.right * indicatorOffsetX + Vector3.up * indicatorOffsetY - Camera.main.transform.forward * 0.25f;;
        Vector3 lookDir = center.position - Camera.main.transform.position;
        lookDir.y = 0;
        Quaternion indicatorRot = Quaternion.LookRotation(lookDir);
        GameObject indicatorGO = Instantiate(indicatorPrefab, indicatorPos, indicatorRot, indicatorParent);
        if(isCritical) indicatorGO.GetComponent<DamageIndicator>().Setup(damage, Color.yellow, isCritical);
        else indicatorGO.GetComponent<DamageIndicator>().Setup(damage, Color.white, isCritical);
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


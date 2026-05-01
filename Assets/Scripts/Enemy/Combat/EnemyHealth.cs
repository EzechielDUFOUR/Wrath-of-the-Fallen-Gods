using UnityEngine;
using System;
using System.Collections.Generic;
using System.Collections;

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
    
    private List<Material> allMaterials = new List<Material>(); // Liste pour stocker tous les matériaux
    [SerializeField] private float deathDissolveRate = 0.0125f;
    [SerializeField] private float deathRefreshRate = 0.025f;
    [SerializeField] private CapsuleCollider targetCollider;

    private List<Projectile> targettingProjectiles = new List<Projectile>();

    void Start()
    {
        // On récupère TOUS les matériaux de TOUS les meshs pour les animer plus tard
        SkinnedMeshRenderer[] allMeshs = GetComponentsInChildren<SkinnedMeshRenderer>();

        foreach (SkinnedMeshRenderer smr in allMeshs)
        {
            // .materials crée une instance unique pour cet ennemi précis
            // (important pour ne pas dissoudre tous les ennemis en même temps)
            allMaterials.AddRange(smr.materials);
        }
        Debug.Log(allMaterials[0]);
    }

    public void Die()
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

        //Destroy(gameObject);
        var cap = GetComponent<CapsuleCollider>();
        if (cap != null && targetCollider != null) 
        {
            int layerToExclude = LayerMask.NameToLayer("Player");
            cap.excludeLayers |= (1 << layerToExclude);
            targetCollider.excludeLayers |= (1 << layerToExclude);
        }
        StartCoroutine(DeathAnimation());
    }

    public void DieWithNoAnimation()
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

        //Destroy(gameObject);
        var cap = GetComponent<CapsuleCollider>();
        if (cap != null && targetCollider != null) 
        {
            int layerToExclude = LayerMask.NameToLayer("Player");
            cap.excludeLayers |= (1 << layerToExclude);
            targetCollider.excludeLayers |= (1 << layerToExclude);
        }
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

    IEnumerator DeathAnimation()
    {
        if (allMaterials.Count > 0)
        {
            float counter = 0;
            while (counter < 0.7f)
            {
                counter += deathDissolveRate;
                foreach (Material mat in allMaterials)
                {
                    if (mat != null)
                        mat.SetFloat("_DissolveAmount", counter);
                    Debug.Log($"{mat.name} dissolveAmount={mat.GetFloat("_DissolveAmount")}");
                }

                yield return new WaitForSeconds(deathRefreshRate);
            }
        }
        Destroy(gameObject);
    }
}


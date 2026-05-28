using UnityEngine;
using System;
using System.Collections.Generic;
using System.Collections;

public class EnemyHealth : MonoBehaviour
{
    public float maxHealth, currentHealth, reservedDamage; // reservedDamage prend en compte les damage qui SERONT appliqués à l'ennemi
    public static event Action OnEnemyDied;
    public EnemyData enemyType;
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

    private bool isDead = false;
    private float coef;

    private Coroutine bleedingRoutine;
    private float bleedingTimer = 0f;

    private List<Projectile> targettingProjectiles = new List<Projectile>();

    void Start()
    {
        SkinnedMeshRenderer[] allMeshs = GetComponentsInChildren<SkinnedMeshRenderer>();

        foreach (SkinnedMeshRenderer smr in allMeshs)
        {
            allMaterials.AddRange(smr.materials);
        }
    }

    public void DieToPlayer()
    {
        if(isDead) return;
        isDead = true;
        foreach(Projectile projectile in targettingProjectiles)
        {
            if(projectile != null)
            {
                projectile.ClearInitialTarget();
            }
        } if (enemyType != null && enemyType.enemyMaxHealth > 0f)
        {
            coef = maxHealth / enemyType.enemyMaxHealth;
        targettingProjectiles.Clear();
        enemyType.dropTable.Roll(); // loots

        coef = 1f;
       
        }

        LootManager.Instance.InstantiateLoot(enemyType.dropTable, lootParent, transform, coef);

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

    public void Die()
    {
        if(isDead) return;
        isDead = true;
        foreach(Projectile projectile in targettingProjectiles)
        {
            if(projectile != null)
            {
                projectile.ClearInitialTarget();
            }
        }
        targettingProjectiles.Clear();
        // On ne register pas la mort dans le compteur 

        var cap = GetComponent<CapsuleCollider>();
        if (cap != null && targetCollider != null) 
        {
            int layerToExclude = LayerMask.NameToLayer("Player");
            cap.excludeLayers |= (1 << layerToExclude);
            targetCollider.excludeLayers |= (1 << layerToExclude);
        }
        StartCoroutine(DeathAnimation());
    }
    
    public void TakeDamageFromPlayer(float damage, bool isCritical = false)
    {
        if(isDead) return;
        currentHealth = Mathf.Max(0, currentHealth-damage);
        if(currentHealth <= 0.1) DieToPlayer();

        ShowIndicator(damage, isCritical);
    }

    public void TakeDamage(float damage, bool isCritical = false)
    {   
        if(isDead) return;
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
                    //Debug.Log($"{mat.name} dissolveAmount={mat.GetFloat("_DissolveAmount")}");
                }

                yield return new WaitForSeconds(deathRefreshRate);
            }
        }
        Destroy(gameObject);
    }

    IEnumerator Bleeding(float damage)
    {
        while (bleedingTimer < 3)
        {
            yield return new WaitForSeconds(1);
            bleedingTimer += 1;
            TakeDamageFromPlayer(damage);
        }
    }

    public void StartBleeding(float damage)
    {
        if (bleedingRoutine != null) bleedingTimer = 0;
        else bleedingRoutine = StartCoroutine(Bleeding(damage));
    }
}


using UnityEngine;
using System;
using System.Collections.Generic;
using System.Collections;
using System.Linq.Expressions;
using TMPro;

public class BossHealth : MonoBehaviour
{
    public float maxHealth, currentHealth, reservedDamage; // reservedDamage prend en compte les damage qui SERONT appliqués à l'ennemi
    public static event Action OnEnemyDied;
    public LayerMask groundMask;
    public Transform center;
    

    [Header("Damage Indicator")]
    [SerializeField] private GameObject indicatorPrefab;
    [SerializeField] private float indicatorOffsetY, indicatorOffsetX;
    public Transform indicatorParent;

    [SerializeField] private Transform bossBarPrefab;
    public Transform bossBarParent;
    public BossDefeatFade bossDefeatFade;
    
    private List<Material> allMaterials = new List<Material>(); // Liste pour stocker tous les matériaux
    [SerializeField] private float deathDissolveRate = 0.0125f;
    [SerializeField] private float deathRefreshRate = 0.025f;
    [SerializeField] private CapsuleCollider targetCollider;

    private BossData bossData;
    private bool isDead = false;
    public bool IsDead { get { return isDead; } }
    private bool diedToPlayer = false;
    private Coroutine bleedingRoutine;
    private float bleedingTimer = 0f;

    private List<Projectile> targettingProjectiles = new List<Projectile>();
    private Transform bossHealthBar;
    private TextMeshProUGUI bossNameText;
    private int phaseIterator = 0;

    public static event Action OnBossDied;
    public static BossHealth Instance {get; private set;} 

    void Awake()
    {
        if(Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
        bossData = GetComponent<BossBehaviour>().bossData;
    }
    void Start()
    {
        maxHealth = bossData.maxHealth;
        currentHealth = maxHealth;
        if(bossBarPrefab != null && bossBarParent != null)
        {
            bossHealthBar = Instantiate(bossBarPrefab, bossBarParent);
            bossHealthBar.GetComponent<BossHealthBar>().SetMaxHealth(maxHealth);

            // Récupère le TextMeshProUGUI dans la barre de vie instanciée et applique le nom du boss
            bossNameText = bossHealthBar.GetComponentInChildren<TextMeshProUGUI>();
            if (bossNameText != null && bossData != null)
            {
                bossNameText.text = bossData.bossName;
            }

            // Transmets la référence du TMP instancié au BossBehaviour pour que
            // les appels à ChangeName() fonctionnent même si le TMP ne peut
            // pas être assigné dans l'inspecteur (prefab).
            var bossBehaviour = GetComponent<BossBehaviour>();
            if (bossBehaviour != null && bossNameText != null)
            {
                bossBehaviour.SetNameText(bossNameText);
            }
        }
        SkinnedMeshRenderer[] allMeshs = GetComponentsInChildren<SkinnedMeshRenderer>();

        foreach (SkinnedMeshRenderer smr in allMeshs)
        {
            allMaterials.AddRange(smr.materials);
        }
    }

    public void DieToPlayer()
    {
        isDead = true;
        diedToPlayer = true;
        foreach(Projectile projectile in targettingProjectiles)
        {
            if(projectile != null)
            {
                projectile.ClearInitialTarget();
            }
        }
        targettingProjectiles.Clear();

        OnEnemyDied?.Invoke();

        //Destroy(gameObject);
        var cap = GetComponent<CapsuleCollider>();
        if (cap != null && targetCollider != null) 
        {
            int layerToExclude = LayerMask.NameToLayer("Player");
            cap.excludeLayers |= (1 << layerToExclude);
            targetCollider.excludeLayers |= (1 << layerToExclude);
        }
        OnBossDied?.Invoke();
        if(PlayerHealth.Instance != null)
        {
            PlayerHealth.Instance.SetInvulnerable(true);
        }
        StartCoroutine(DeathAnimation());

        bossDefeatFade?.TriggerFade();
    }

    public void Die()
    {
        isDead = true;
        diedToPlayer = false;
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
        if(bossHealthBar != null) bossHealthBar.GetComponent<BossHealthBar>().SetHealth(currentHealth);
        
        if(bossData != null && bossData.phases != null && bossData.phases.Count > 0)
        {
            float currentPercent = (maxHealth > 0f) ? (currentHealth / maxHealth) * 100f : 0f;
            while (phaseIterator + 1 < bossData.phases.Count && bossData.phases[phaseIterator + 1] != null && currentPercent <= bossData.phases[phaseIterator + 1].healthPercent)
            {
                phaseIterator++;
                var nextAttack = bossData.phases[phaseIterator].newAttack;
                var newName = bossData.phases[phaseIterator].bossName;
                var bossBehaviour = GetComponent<BossBehaviour>();
                if (nextAttack != null) bossBehaviour?.AddAttack(nextAttack);
                if (!string.IsNullOrEmpty(newName))
                {
                    bossBehaviour?.ChangeName(newName);
                    if (bossNameText != null) bossNameText.text = newName;
                }
            }
        }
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

        if (diedToPlayer)
        {
            bool playerAlive = PlayerHealth.Instance != null && PlayerHealth.Instance.currentHealth > 0f;
            if (playerAlive)
            {
                GameEvents.Instance.ChangeState(GameEvents.GameState.Win);
            }
        }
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


using UnityEngine;
using System;
using System.Collections.Generic;
using UnityEngine.VFX;
using System.Collections;

public class PlayerHealth : MonoBehaviour
{
    public static PlayerHealth Instance {get; private set;}
    public float currentHealth; 
    public float maxHealth;
    private float oldCoef;
    public float noDamageTimer;
    private bool isDead = false;
    private bool isInvulnerable = false;

    [Header("Damage Indicator")]
    [SerializeField] private GameObject indicatorPrefab;
    [SerializeField] private Animator _animator;
    [SerializeField] private float indicatorOffsetY, indicatorOffsetX;
    public Transform indicatorParent;
    private Transform center;
    [SerializeField] private float bumpStrength = 3f;
    private Rigidbody rb;
    [SerializeField] private Transform playerModelRoot;
    [SerializeField] private GameObject deathPulsePrefab;
    public static event Action OnPlayerDeath;
    public static event Action<Transform> OnPlayerDamaged;

    private List<Material> allMaterials = new List<Material>();
    [SerializeField] private float deathDissolveRate = 0.005f;
    [SerializeField] private float deathRefreshRate = 0.02544776f;
    [SerializeField] private CapsuleCollider targetCollider;
    [SerializeField] private VisualEffect DeathVFX;

    void Awake()
    {
        if(Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
        noDamageTimer = 0f;
        rb = GetComponent<Rigidbody>();

        PlayerSetup setup = GetComponent<PlayerSetup>();
        if(setup != null && setup.centerPoint != null) center = setup.centerPoint;
    }

    void Start()
    {
        currentHealth = PlayerData.Instance.maxHealth * PlayerData.Instance.coefHealth;
        maxHealth = currentHealth;
        oldCoef = PlayerData.Instance.coefHealth;
        _animator = GetComponentInChildren<Animator>();

        SkinnedMeshRenderer[] allMeshs = GetComponentsInChildren<SkinnedMeshRenderer>();
        foreach (SkinnedMeshRenderer smr in allMeshs)
        {
            allMaterials.AddRange(smr.materials);
        }
    }

    void Update()
    {
        if (oldCoef != PlayerData.Instance.coefHealth)
        {
            float oldMaxHealth = maxHealth;

            maxHealth = Mathf.Round(maxHealth / oldCoef * PlayerData.Instance.coefHealth * 2f) / 2f;
            oldCoef = PlayerData.Instance.coefHealth;

            float healDifferential = maxHealth - oldMaxHealth;
            if (healDifferential > 0f)
                Heal(healDifferential);
        }
        noDamageTimer += Time.deltaTime;
    }

    public void TakeDamage(float amount, Transform attacker)
    {
        if(isDead) return;

        // If player is invulnerable (e.g. Athena ability), don't reduce health
        // but still notify listeners so abilities (like Athena spears) can react to the hit.
        if (isInvulnerable)
        {
            OnPlayerDamaged?.Invoke(attacker);
            return;
        }

        if (UnityEngine.Random.Range(1, 101) <= (Mathf.Min(PlayerData.Instance.dodgeProbablity * PlayerData.Instance.coefDodge, 0.9f) * 100)) return;

        // Si Hades active et possède des souls, la plus vieille prend les dégâts à notre place
        if (DivinityManager.Instance != null && DivinityManager.Instance.mainDivinity != null)
        {
            var mainAbility = DivinityManager.Instance.mainDivinity.ability;
            if (mainAbility is HadesAbility)
            {
                HadesAbility hades = mainAbility as HadesAbility;
                PlayerSetup player = GameManager.Instance != null ? GameManager.Instance.player : null;
                if (player != null)
                {
                    AbilityHandler handler = player.GetComponent<AbilityHandler>();
                    if (handler != null && handler.IsAbilityActive(hades))
                    {
                        bool consumed = hades.TryConsumeOldestSoul();
                        if (consumed)
                        {
                            return;
                        }
                    }
                }
            }
        }

        float newAmount = amount * Mathf.Max(0.1f, 1-(PlayerData.Instance.armor * PlayerData.Instance.coefArmor));
        currentHealth -= newAmount;
        noDamageTimer = 0f;

        if(currentHealth <= 0)
        {
            currentHealth = 0;
            if(!isDead) Die();
        }
        Vector3 attackerPosition = attacker != null ? attacker.position : transform.position;
        BumpFrom(attackerPosition);
        ShowIndicator(newAmount, Color.red, false);

        OnPlayerDamaged?.Invoke(attacker);
    }

    public bool IsInvulnerable() => isInvulnerable;

    public void SetInvulnerable(bool value)
    {
        isInvulnerable = value;
    }

    public void Heal(float amount)
    {
        if (!isDead)
        {
            currentHealth += amount;
            if(currentHealth >= maxHealth)
                currentHealth = maxHealth;
            currentHealth = Mathf.Round(currentHealth * 100f) / 100f;

            ShowIndicator(amount, Color.green, false);
        }
    }

    private void ShowIndicator(float damage, Color color, bool isCritical)
    {
        Vector3 indicatorPos = center.position + Camera.main.transform.right * indicatorOffsetX + Vector3.up * indicatorOffsetY - Camera.main.transform.forward * 0.25f;;
        Vector3 lookDir = center.position - Camera.main.transform.position;
        lookDir.y = 0;
        Quaternion indicatorRot = Quaternion.LookRotation(lookDir);
        GameObject indicatorGO = Instantiate(indicatorPrefab, indicatorPos, indicatorRot, indicatorParent);
        indicatorGO.GetComponent<DamageIndicator>().Setup(damage, color, false);
    }

    private void BumpFrom(Vector3 attackerPosition)
    {
        Vector3 direction = (transform.position - attackerPosition).normalized;
        if(rb != null)
            rb.AddForce(direction*bumpStrength, ForceMode.Impulse);
    }

    private void Die()
    {
        if (isDead) return;
        isDead = true;
        DisablePlayerScriptsExceptModel();
        GameObject deathPulse = Instantiate(deathPulsePrefab, transform.position, Quaternion.identity);

        StartCoroutine(DeathAnimation());
        if (DeathVFX != null) DeathVFX.Play();

        _animator.SetBool("isDying", true);
        OnPlayerDeath?.Invoke();
    }

    public void OnDeathAnimationFinished()
    {
        Destroy(gameObject);
        GameEvents.Instance.ChangeState(GameEvents.GameState.GameOver);
    }

    private void DisablePlayerScriptsExceptModel()
    {
        var allScripts = GetComponentsInChildren<MonoBehaviour>(true);
        foreach (var script in allScripts)
        {
            if (script == this) continue;
            if (playerModelRoot != null && script.transform.IsChildOf(playerModelRoot)) continue;
            script.enabled = false;
        }

        var rb = GetComponent<Rigidbody>();
        if (rb != null)
        {
            rb.linearVelocity = Vector3.zero;
            rb.angularVelocity = Vector3.zero;
            rb.isKinematic = true;
        }
    }

    IEnumerator DeathAnimation()
    {
        if (DeathVFX != null) DeathVFX.Play();

        if (allMaterials.Count > 0)
        {
            float counter = 0;
            while (counter < .7f)
            {
                counter += deathDissolveRate;
                foreach (Material mat in allMaterials)
                {
                    if (mat != null)
                        mat.SetFloat("_DissolveAmount", counter);
                }

                yield return new WaitForSeconds(deathRefreshRate);
            }
        }
    }
}

using System.Reflection;
using UnityEngine;

public class PlayerHealth : MonoBehaviour
{
    public static PlayerHealth Instance{get; private set;}
    public float currentHealth; 
    public float maxHealth;
    public bool isInvincible = false;
    private float invincibilityTimer, invincibilityDuration = .15f;
    private float oldCoef;
    public float noDamageTimer;

    [Header("Damage Indicator")]
    [SerializeField] private GameObject indicatorPrefab;
    [SerializeField] private float indicatorOffsetY, indicatorOffsetX;
    public Transform indicatorParent;
    private Transform center;

    void Awake()
    {
        if(Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
        invincibilityTimer = 0f;
        noDamageTimer = 0f;

        PlayerSetup setup = GetComponent<PlayerSetup>();
        if(setup != null && setup.centerPoint != null) center = setup.centerPoint;
    }

    void Start()
    {
        currentHealth = PlayerData.Instance.maxHealth * PlayerData.Instance.coefHealth;
        maxHealth = currentHealth;
        oldCoef = PlayerData.Instance.coefHealth;        
    }


    void Update()
    {
        if (oldCoef != PlayerData.Instance.coefHealth)
        {
            maxHealth = Mathf.Round(maxHealth / oldCoef * PlayerData.Instance.coefHealth * 2f) / 2f;
            oldCoef = PlayerData.Instance.coefHealth;
        }
        if (isInvincible)
        {
            invincibilityTimer += Time.deltaTime;
            if(invincibilityTimer >= invincibilityDuration)
            {
                isInvincible = false;
                invincibilityTimer = 0f;
            }
        }
        noDamageTimer += Time.deltaTime;
    }

    public void TakeDamage(float amount)
    {
        if(isInvincible) return;
        if (Random.Range(1, 101) <= (Mathf.Min(PlayerData.Instance.dodgeProbablity * PlayerData.Instance.coefDodge, 0.9f) * 100)) return;
        currentHealth -= amount * Mathf.Max(0f, 1-(PlayerData.Instance.armor * PlayerData.Instance.coefArmor));
        isInvincible = true;
        invincibilityTimer = 0f;
        noDamageTimer = 0f;

        if(currentHealth <= 0)
        {
            currentHealth = 0;
            Die();
        }
        ShowIndicator(amount);
    }

    public void Heal(float amount)
    {
        currentHealth += amount;
        if(currentHealth >= maxHealth)
            currentHealth = maxHealth;
        currentHealth = Mathf.Round(currentHealth * 100f) / 100f;
    }

    private void Die()
    {
        Destroy(gameObject);
    }

    private void ShowIndicator(float damage)
    {
        Vector3 indicatorPos = center.position + Camera.main.transform.right * indicatorOffsetX + Vector3.up * indicatorOffsetY - Camera.main.transform.forward * 0.25f;;
        Vector3 lookDir = center.position - Camera.main.transform.position;
        lookDir.y = 0;
        Quaternion indicatorRot = Quaternion.LookRotation(lookDir);
        GameObject indicatorGO = Instantiate(indicatorPrefab, indicatorPos, indicatorRot, indicatorParent);
        indicatorGO.GetComponent<DamageIndicator>().Setup(damage, false, true);
    }
}

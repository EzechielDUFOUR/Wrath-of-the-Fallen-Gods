using UnityEngine;

public class PlayerHealth : MonoBehaviour
{
    public static PlayerHealth Instance{get; private set;}
    public float currentHealth; 
    public float maxHealth;
    private float oldCoef;
    public float noDamageTimer;

    [Header("Damage Indicator")]
    [SerializeField] private GameObject indicatorPrefab;
    [SerializeField] private float indicatorOffsetY, indicatorOffsetX;
    public Transform indicatorParent;
    private Transform center;
    [SerializeField] private float bumpStrength = 3f;
    private Rigidbody rb;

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

    public void TakeDamage(float amount, Vector3 attackerPosition)
    {
        if (Random.Range(1, 101) <= (Mathf.Min(PlayerData.Instance.dodgeProbablity * PlayerData.Instance.coefDodge, 0.9f) * 100)) return;
        float newAmount = amount * Mathf.Max(0f, 1-(PlayerData.Instance.armor * PlayerData.Instance.coefArmor));
        currentHealth -= newAmount;
        noDamageTimer = 0f;

        if(currentHealth <= 0)
        {
            currentHealth = 0;
            Die();
        }
        BumpFrom(attackerPosition);
        ShowIndicator(newAmount, Color.red, false);
    }

    public void Heal(float amount)
    {
        currentHealth += amount;
        if(currentHealth >= maxHealth)
            currentHealth = maxHealth;
        currentHealth = Mathf.Round(currentHealth * 100f) / 100f;

        ShowIndicator(amount, Color.green, false);
    }

    private void Die()
    {
        Destroy(gameObject);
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
}

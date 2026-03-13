using System.Reflection;
using UnityEngine;

public class PlayerHealth : MonoBehaviour
{
    public static PlayerHealth Instance{get; private set;}
    public float currentHealth; 
    public float maxHealth;
    public bool isInvincible = false;
    private float timer, invincibilityDuration = .15f;
    private float oldCoef;

    void Awake()
    {
        if(Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
        timer = 0f;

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
            timer += Time.deltaTime;
            if(timer >= invincibilityDuration)
            {
                isInvincible = false;
                timer = 0f;
            }
        }
        if(currentHealth <= 0)
        {
            currentHealth = 0;
            Destroy(gameObject); // mort (nulle pour l'instant)
        }
    }

    public void TakeDamage(float amount)
    {
        if(isInvincible) return;
        currentHealth -= amount;
        isInvincible = true;
        timer = 0f;
    }

    public void Heal(float amount)
    {
        currentHealth += amount;
        if(currentHealth >= maxHealth)
            currentHealth = maxHealth;
        currentHealth = Mathf.Round(currentHealth * 100f) / 100f;
    }
}

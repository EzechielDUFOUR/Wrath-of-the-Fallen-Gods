using UnityEngine;

public class PlayerHealth : MonoBehaviour
{
    public static PlayerHealth Instance{get; private set;}
    public float currentHealth; 
    public CharacterData characterType; // Gère les différentes classes de personnages qui ont des caractéristiques spécifiques
    public float maxHealth;
    public bool isInvincible = false;
    private float timer, invincibilityDuration = .15f;

    void Awake()
    {
        characterType = CharacterManager.Instance.characterPicked;
        timer = 0f;
        currentHealth = characterType.maxHealth;
        maxHealth = currentHealth;
    }
    void Start()
    {
        if(Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
    }

    void Update()
    {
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
        Debug.Log("Taking damage");
    }

    public void Heal(float amount)
    {
        currentHealth += amount;
        if(currentHealth >= PlayerData.Instance.maxHealth)
            currentHealth = PlayerData.Instance.maxHealth;
    }
}

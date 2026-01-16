using UnityEngine;
using UnityEngine.TextCore.Text;

public class PlayerHealth : MonoBehaviour
{

    public float currentHealth; 
    public CharacterData characterType; // Gère les différentes classes de personnages qui ont des caractéristiques spécifiques
    
    private bool isInvincible = false;
    private float timer, invincibilityDuration = .5f;

    void Awake()
    {
        characterType = CharacterManager.Instance.characterPicked;
        timer = 0f;
        currentHealth = characterType.maxHealth;
    }
    void Start()
    {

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
        currentHealth -= amount;
        isInvincible = true;
        timer = 0f;
    }

    public void Heal(float amount)
    {
        currentHealth += amount;
        if(currentHealth >= characterType.maxHealth)
            currentHealth = characterType.maxHealth;
    }

    private void OnTriggerEnter(Collider other)
    {
        if(other.CompareTag("Enemy") && !isInvincible)
        {
            TakeDamage(10f); // Changer les damages dynamiquement
        }
    }
}

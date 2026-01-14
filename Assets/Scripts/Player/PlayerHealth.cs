using UnityEngine;

public class PlayerHealth : MonoBehaviour
{

    public float currentHealth; 
    public CharacterData characterClass; // Gère les différentes classes de personnages qui ont des caractéristiques spécifiques
    
    private bool isInvincible = false;
    private float timer, invincibilityDuration = .5f;
    
    void Start()
    {
        timer = 0f;
        currentHealth = characterClass.maxHealth;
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

    private void OnTriggerEnter(Collider other)
    {
        if(other.CompareTag("Enemy") && !isInvincible)
        {
            TakeDamage(10f); // Changer les damages dynamiquement
        }
    }
}

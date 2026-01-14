using TMPro;
using UnityEngine;

public class HealthBar : MonoBehaviour
{
    public Transform player;
    private TextMeshProUGUI healthText;
    private PlayerHealth playerHealth;
    void Start()
    {
        healthText = GetComponent<TextMeshProUGUI>();
        if(player != null)
        {
            playerHealth = player.GetComponent<PlayerHealth>();
        }
    }

    void Update()
    {
        if(playerHealth != null)
        {
            // $ indique qu'on insère des var dans la chaine de caractères
            // {} permet d'évaluer la variable
            healthText.text = $"Health : {playerHealth.currentHealth} / {playerHealth.characterType.maxHealth}";
        }
    }
}

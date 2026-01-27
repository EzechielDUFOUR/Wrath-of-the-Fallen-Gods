using TMPro;
using UnityEngine;

public class HealthBar : MonoBehaviour
{
    public Transform player;
    private TextMeshProUGUI healthText;
    void Start()
    {
        healthText = GetComponent<TextMeshProUGUI>();
    }

    void Update()
    {
        if(healthText != null && PlayerHealth.Instance != null)
        {
            healthText.text = $"Health : {PlayerHealth.Instance.currentHealth} / {PlayerHealth.Instance.maxHealth}";
        }
    }
}

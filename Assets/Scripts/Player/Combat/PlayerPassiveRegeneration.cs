using UnityEngine;

public class PlayerPassiveRegeneration : MonoBehaviour
{
    private PlayerHealth playerHealth;
    private float timer;
    [SerializeField] private float regenerationRate;

    void Awake()
    {
        playerHealth = GetComponent<PlayerHealth>();
    }
    void Start()
    {
        timer = 0f;
    }

    void Update()
    {
        timer += Time.deltaTime;
        if(playerHealth.currentHealth <= playerHealth.maxHealth && timer >= regenerationRate)
        {
            playerHealth.Heal(PlayerData.Instance.regenerationAmount);
            timer = 0f;
        }
    }
}

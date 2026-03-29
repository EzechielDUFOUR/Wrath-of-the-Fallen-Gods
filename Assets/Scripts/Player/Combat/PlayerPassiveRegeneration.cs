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

        if(playerHealth.currentHealth <= playerHealth.maxHealth && timer >= regenerationRate && playerHealth.noDamageTimer >= 4f)
        {
            playerHealth.Heal((PlayerData.Instance.maxHealth * PlayerData.Instance.coefHealth) * (PlayerData.Instance.regenerationAmount * PlayerData.Instance.coefRegeneration));
            timer = 0f;
        }
    }
}

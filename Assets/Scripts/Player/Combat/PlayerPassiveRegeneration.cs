using UnityEngine;

public class PlayerPassiveRegeneration : MonoBehaviour
{
    private CharacterData characterType;
    private PlayerHealth playerHealth;
    private float timer;
    [SerializeField] private float regenerationRate;

    void Awake()
    {
        characterType = CharacterManager.Instance.characterPicked;
        playerHealth = GetComponent<PlayerHealth>();

    }
    void Start()
    {
        timer = 0f;
    }

    void Update()
    {
        timer += Time.deltaTime;
        if(playerHealth.currentHealth <= characterType.maxHealth && timer >= regenerationRate)
        {
            playerHealth.Heal(characterType.regenerationAmount);
            timer = 0f;
        }
        
    }
}

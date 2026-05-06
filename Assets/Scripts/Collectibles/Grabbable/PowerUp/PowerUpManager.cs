using System.Collections;
using UnityEngine;

public class PowerUpManager : MonoBehaviour
{
    public static PowerUpManager Instance {get; private set; }
    [SerializeField] private float powerUpDuration = 15f;

    [Header("SpeedPowerUp")]
    [SerializeField] private float speedPowerUpMultiplier = 2f;

    private Coroutine speedPowerUpCoroutine;
    private float currentSpeedOffset; // Stocke le montant ajouté par le powerup
    private bool isSpeedPowerUpActive = false;
    private bool isSubscribed = false;

    void Awake()
    {
        if(Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
    }

    void OnEnable() { TrySubscribe(); }
    void Start() { TrySubscribe(); }
    void OnDisable() { TryUnsubscribe(); }

    private void TrySubscribe()
    {
        if (isSubscribed || PowerupEventBus.Instance == null) return;
        PowerupEventBus.Instance.Subscribe(PowerupType.PowerupTypes.SpeedPowerUp, BoostMoveSpeed);
        PowerupEventBus.Instance.Subscribe(PowerupType.PowerupTypes.HeartPowerUp, GainHealth);
        isSubscribed = true;
    }

    private void TryUnsubscribe()
    {
        if (!isSubscribed || PowerupEventBus.Instance == null) return;
        PowerupEventBus.Instance.Unsubscribe(PowerupType.PowerupTypes.SpeedPowerUp, BoostMoveSpeed);
        PowerupEventBus.Instance.Unsubscribe(PowerupType.PowerupTypes.HeartPowerUp, GainHealth);
        isSubscribed = false;
    }

    void GainHealth()
    {
        PlayerHealth.Instance.Heal(PlayerHealth.Instance.maxHealth/2);
    }

    void BoostMoveSpeed()
    {
        // Si un bonus est déjà actif, on retire d'abord l'ancien offset pour ne pas stacker à l'infini
        if(isSpeedPowerUpActive)
        {
            if(speedPowerUpCoroutine != null) StopCoroutine(speedPowerUpCoroutine);
            PlayerData.Instance.moveSpeed -= currentSpeedOffset;
        }

        // Calcul du nouvel offset basé sur la vitesse actuelle (incluant d'éventuels nouveaux buffs permanents)
        currentSpeedOffset = PlayerData.Instance.moveSpeed * (speedPowerUpMultiplier - 1f);
        
        PlayerData.Instance.moveSpeed += currentSpeedOffset;
        isSpeedPowerUpActive = true;
        
        speedPowerUpCoroutine = StartCoroutine(SpeedPowerUpCoroutine());
    }

    IEnumerator SpeedPowerUpCoroutine()
    {
        yield return new WaitForSeconds(powerUpDuration);
        
        // On retire uniquement ce qu'on a ajouté
        PlayerData.Instance.moveSpeed -= currentSpeedOffset;
        
        currentSpeedOffset = 0f;
        isSpeedPowerUpActive = false;
        speedPowerUpCoroutine = null;
    }
}
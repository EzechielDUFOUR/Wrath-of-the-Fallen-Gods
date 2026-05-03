using System.Collections;
using UnityEngine;

public class PowerUpManager : MonoBehaviour
{
    public static PowerUpManager Instance {get; private set; }
    [SerializeField] private float powerUpDuration = 15f;


    [Header("SpeedPowerUp")]
    [SerializeField] private float speedPowerUpMultiplier = 2f;


    private Coroutine speedPowerUpCoroutine;
    private float baseMoveSpeed;
    private bool isSpeedPowerUpActive = false;
    private bool isSubscribed = false;
    // liste weaponsequipped; liste buffs;

    void Awake()
    {
        if(Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
    }


    void OnEnable()
    {
        TrySubscribe();
    }

    void Start()
    {
        TrySubscribe();
    }

    void OnDisable()
    {
        TryUnsubscribe();
    }

    private void TrySubscribe()
    {
        if (isSubscribed) return;

        if (PowerupEventBus.Instance == null) return;

        PowerupEventBus.Instance.Subscribe(PowerupType.PowerupTypes.SpeedPowerUp, BoostMoveSpeed);
        PowerupEventBus.Instance.Subscribe(PowerupType.PowerupTypes.HeartPowerUp, GainHealth);
        // magnet géré dans grabXP
        isSubscribed = true;
    }

    private void TryUnsubscribe()
    {
        if (!isSubscribed) return;

        if (PowerupEventBus.Instance == null)
        {
            isSubscribed = false;
            return;
        }

        PowerupEventBus.Instance.Unsubscribe(PowerupType.PowerupTypes.SpeedPowerUp, BoostMoveSpeed);
        PowerupEventBus.Instance.Unsubscribe(PowerupType.PowerupTypes.HeartPowerUp, GainHealth);
        // magnet géré dans grabXP
        isSubscribed = false;
    }

    void GainHealth()
    {
        PlayerHealth.Instance.Heal(PlayerHealth.Instance.maxHealth/2);
    }

    void BoostMoveSpeed()
    {
        if(speedPowerUpCoroutine != null)
        {
            StopCoroutine(speedPowerUpCoroutine);
        }
        if (!isSpeedPowerUpActive)
        {
            baseMoveSpeed = PlayerData.Instance.moveSpeed;
        }

        isSpeedPowerUpActive = true;
        PlayerData.Instance.moveSpeed = baseMoveSpeed * speedPowerUpMultiplier;
        speedPowerUpCoroutine = StartCoroutine(SpeedPowerUpCoroutine());
    }

    IEnumerator SpeedPowerUpCoroutine()
    {
        yield return new WaitForSeconds(powerUpDuration);
        PlayerData.Instance.moveSpeed = baseMoveSpeed;
        isSpeedPowerUpActive = false;
        speedPowerUpCoroutine = null;
    }
}

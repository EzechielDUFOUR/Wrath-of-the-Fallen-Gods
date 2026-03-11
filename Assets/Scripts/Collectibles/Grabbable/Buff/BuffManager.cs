using System.Collections;
using UnityEngine;

public class BuffManager : MonoBehaviour
{
    public static BuffManager Instance {get; private set; }
    [SerializeField] private float buffDuration = 15f;


    [Header("SpeedBoost")]
    [SerializeField] private float speedBoostMultiplier = 2f;


    private Coroutine speedBoostCoroutine;
    private float baseMoveSpeed;
    private bool isSpeedBoostActive = false;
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
        if (PowerupEventBus.Instance != null){
        PowerupEventBus.Instance.Subscribe(PowerupType.PowerupTypes.SpeedBoost, BoostMoveSpeed);
        PowerupEventBus.Instance.Subscribe(PowerupType.PowerupTypes.HeartBuff, GainHealth);
        // magnet géré dans grabXP
        }
    }
    void OnDisable()
    {
        if (PowerupEventBus.Instance != null){
        PowerupEventBus.Instance.Unsubscribe(PowerupType.PowerupTypes.SpeedBoost, BoostMoveSpeed);
        PowerupEventBus.Instance.Unsubscribe(PowerupType.PowerupTypes.HeartBuff, GainHealth);
        // magnet géré dans grabXP
        }
    }

    void GainHealth()
    {
        PlayerHealth.Instance.Heal(PlayerHealth.Instance.maxHealth/2);
    }

    void BoostMoveSpeed()
    {
        if(speedBoostCoroutine != null)
        {
            StopCoroutine(speedBoostCoroutine);
        }
        if (!isSpeedBoostActive)
        {
            baseMoveSpeed = PlayerData.Instance.moveSpeed;
        }

        isSpeedBoostActive = true;
        PlayerData.Instance.moveSpeed = baseMoveSpeed * speedBoostMultiplier;
        speedBoostCoroutine = StartCoroutine(SpeedBoostCoroutine());
    }

    IEnumerator SpeedBoostCoroutine()
    {
        yield return new WaitForSeconds(buffDuration);
        PlayerData.Instance.moveSpeed = baseMoveSpeed;
        isSpeedBoostActive = false;
        speedBoostCoroutine = null;
    }
}

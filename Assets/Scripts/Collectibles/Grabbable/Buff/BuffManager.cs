using System.Collections;
using UnityEngine;

public class BuffManager : MonoBehaviour
{
    public static BuffManager Instance {get; private set; }
    [SerializeField] private float buffDuration = 15f;
    
    [Header("JumpBoost")]
    [SerializeField] private float jumpBoostMultiplier = 2f; // boost du jumpBoost

    [Header("SpeedBoost")]
    [SerializeField] private float speedBoostMultiplier = 2f;


    private Coroutine jumpBoostCoroutine;
    private Coroutine speedBoostCoroutine;
    private Coroutine fireBuffCoroutine;
    private float baseJumpForce;
    private float baseMoveSpeed;
    private bool isJumpBoostActive = false;
    private bool isSpeedBoostActive = false;
    private bool isFireBuffActive = false;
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
        PowerupEventBus.Instance.Subscribe(PowerupType.PowerupTypes.JumpBoost, BoostJumpHeight);
        PowerupEventBus.Instance.Subscribe(PowerupType.PowerupTypes.SpeedBoost, BoostMoveSpeed);
        PowerupEventBus.Instance.Subscribe(PowerupType.PowerupTypes.HeartBuff, GainHealth);
        PowerupEventBus.Instance.Subscribe(PowerupType.PowerupTypes.FireBuff, Burn);
        // magnet géré dans grabXP
        }
    }
    void OnDisable()
    {
        if (PowerupEventBus.Instance != null){
        PowerupEventBus.Instance.Unsubscribe(PowerupType.PowerupTypes.JumpBoost, BoostJumpHeight);
        PowerupEventBus.Instance.Unsubscribe(PowerupType.PowerupTypes.SpeedBoost, BoostMoveSpeed);
        PowerupEventBus.Instance.Unsubscribe(PowerupType.PowerupTypes.HeartBuff, GainHealth);
        PowerupEventBus.Instance.Unsubscribe(PowerupType.PowerupTypes.FireBuff, Burn);
        // magnet géré dans grabXP
        }
    }

    void GainHealth()
    {
        PlayerHealth.Instance.Heal(PlayerHealth.Instance.maxHealth/2);
    }

    void Burn()
    {
        if(fireBuffCoroutine != null)
        {
            StopCoroutine(fireBuffCoroutine);
        }
        if (!isFireBuffActive)
        {
            PlayerData.Instance.hasFireBuff = false;
        }
        isFireBuffActive = true;
        PlayerData.Instance.hasFireBuff = true;
        fireBuffCoroutine = StartCoroutine(FireBuffCoroutine());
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

    void BoostJumpHeight()
    {
        if(jumpBoostCoroutine != null)
        {
            StopCoroutine(jumpBoostCoroutine);
        }
        if (!isJumpBoostActive)
        {
            baseJumpForce = PlayerData.Instance.jumpForce;
        }

        isJumpBoostActive = true;
        PlayerData.Instance.jumpForce = baseJumpForce * jumpBoostMultiplier;
        jumpBoostCoroutine = StartCoroutine(JumpBoostCoroutine());
    }

    IEnumerator JumpBoostCoroutine() // On ajoute le buff, on attend, on le retire
    {
        yield return new WaitForSeconds(buffDuration);
        PlayerData.Instance.jumpForce = baseJumpForce;
        isJumpBoostActive = false;
        jumpBoostCoroutine = null;
    }

    IEnumerator SpeedBoostCoroutine()
    {
        yield return new WaitForSeconds(buffDuration);
        PlayerData.Instance.moveSpeed = baseMoveSpeed;
        isSpeedBoostActive = false;
        speedBoostCoroutine = null;
    }

    IEnumerator FireBuffCoroutine()
    {
        yield return new WaitForSeconds(buffDuration);
        PlayerData.Instance.hasFireBuff = false;
        isFireBuffActive = false;
        fireBuffCoroutine = null;
    }
}

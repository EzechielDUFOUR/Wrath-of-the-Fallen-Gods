using System.Collections;
using UnityEngine;

public class BuffManager : MonoBehaviour
{
    public static BuffManager Instance {get; private set; }
    [SerializeField] private float buffDuration = 15f;
    
    [Header("JumpBoost")]
    [SerializeField] private float jumpBoost = 2f; // boost du jumpBoost

    [Header("SpeedBoost")]
    [SerializeField] private float speedBoost = 2f;


    private Coroutine jumpBoostCoroutine;
    private Coroutine speedBoostCoroutine;
    private float baseJumpForce;
    private float baseMoveSpeed;
    private bool isJumpBoostActive = false;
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
        GameEvents.OnJumpBoostCollected += BoostJumpHeight;
        GameEvents.OnSpeedBoostCollected += BoostMoveSpeed;
        GameEvents.OnHeartBuffCollected += GainHealth;
    }
    void OnDisable()
    {
        GameEvents.OnJumpBoostCollected -= BoostJumpHeight;
        GameEvents.OnSpeedBoostCollected -= BoostMoveSpeed;
        GameEvents.OnHeartBuffCollected -= GainHealth;
    }

    void GainHealth()
    {
        PlayerHealth.Instance.Heal(PlayerHealth.Instance.maxHealth/2);
    }

    void BoostMoveSpeed()
    {
        if(speedBoostCoroutine != null)
        {
            StopCoroutine(SpeedBoostCoroutine());
        }
        if (!isSpeedBoostActive)
        {
            baseMoveSpeed = PlayerData.Instance.moveSpeed;
        }

        isSpeedBoostActive = true;
        PlayerData.Instance.moveSpeed = baseMoveSpeed * speedBoost;
        jumpBoostCoroutine = StartCoroutine(SpeedBoostCoroutine());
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
        PlayerData.Instance.jumpForce = baseJumpForce * jumpBoost;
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
}

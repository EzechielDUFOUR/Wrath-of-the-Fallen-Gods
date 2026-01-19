using System.Collections;
using Unity.VisualScripting;
using UnityEngine;

public class BuffManager : MonoBehaviour
{
    public static BuffManager Instance {get; private set; }
    [Header("JumpBoost")]
    [SerializeField] private float jumpBoost = 2f; // boost du jumpBoost
    [SerializeField] private float buffDuration = 15f;

    private Coroutine jumpBoostCoroutine;
    private float baseJumpForce;
    private bool isJumpBoostActive = false;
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
    }
    void OnDisable()
    {
        GameEvents.OnJumpBoostCollected -= BoostJumpHeight;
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
}

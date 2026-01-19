using System.Collections.Generic;
using UnityEngine;

public class PlayerData : MonoBehaviour
{
    public int playerLevel;
    public int goldAmount;
    public int xpAmount;
    public float jumpForce;
    public float moveSpeed;


    [Header("Buffs")]
    [SerializeField] private float jumpBoost = 2f; // boost du jumpBoost

    // liste weaponsequipped; liste buffs;

    public void Start()
    {
        jumpForce = CharacterManager.Instance.characterPicked.jumpForce;
        moveSpeed = CharacterManager.Instance.characterPicked.moveSpeed;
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
        jumpForce += jumpBoost;
    }
}






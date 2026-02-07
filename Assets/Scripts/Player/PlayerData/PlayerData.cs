using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class PlayerData : MonoBehaviour
{
    public static PlayerData Instance {get; private set; }
    public int playerLevel;
    public int goldAmount;
    public int xpAmount;
    public float jumpForce;
    public float moveSpeed;
    public float maxHealth;

    // coefs pour les upgrade
    public float coefHealth = 1f;
    public float coefDamage = 1f;
    public float coefAttackSpeed = 1f;
    public float coefMoveSpeed = 1f;
    public float coefBulletSpeed = 1f;
    public bool hasFireBuff;

    private void Awake()
    {
        if(Instance != null && Instance)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
    }

    public void Start()
    {
        jumpForce = CharacterManager.Instance.characterPicked.jumpForce;
        moveSpeed = CharacterManager.Instance.characterPicked.moveSpeed;
        maxHealth = CharacterManager.Instance.characterPicked.maxHealth;
        hasFireBuff = false;
    }
}

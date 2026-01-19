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
        PlayerData.Instance.jumpForce = CharacterManager.Instance.characterPicked.jumpForce;
        PlayerData.Instance.moveSpeed = CharacterManager.Instance.characterPicked.moveSpeed;
    }
}






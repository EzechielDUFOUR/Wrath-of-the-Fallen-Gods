using UnityEngine;

public class PlayerLevel : MonoBehaviour
{
    public PlayerData playerData;
    public void IncreaseXP(int amount)
    {
        playerData.xpAmount += amount;
    }
    public int GetXPRequired(int level)
    {
        return Mathf.RoundToInt(10 *  Mathf.Pow(1.25f, level)); // fonction de définition des niveaux d'xp exponentiels
    }

    public void LevelUp()
    {
        playerData.playerLevel++;
    }

    public void Awake()
    {
        playerData = GetComponent<PlayerData>();
    }

    public void Update()
    {
        if(playerData.xpAmount >= GetXPRequired(playerData.playerLevel))
        {
            playerData.xpAmount -= GetXPRequired(playerData.playerLevel);
            LevelUp();
        }
    }
}

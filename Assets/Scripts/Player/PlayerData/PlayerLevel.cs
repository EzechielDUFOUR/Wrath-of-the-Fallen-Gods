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
        return Mathf.RoundToInt(5 *  Mathf.Pow(1.25f, level)); // fonction de définition des niveaux d'xp exponentiels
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
            ApplyLevelUpgradeBonus();
            GameEvents.Instance?.ChangeState(GameEvents.GameState.LevelUp); // on trigger l'event de levelup
        }
    }

    // Selon la divinité choisie, une stat spécifique s'up à chaque levelup
    private void ApplyLevelUpgradeBonus()
{
    float value = DivinityManager.Instance.mainDivinity.levelUpgradeValue;

    switch (DivinityManager.Instance.mainDivinity.levelUpgrade)
    {
        case DivinityStats.HEALTH:
            playerData.coefHealth += value;
            break;
        // case DivinityStats.ATTACK:
        //     playerData.coefDamage += value;
        //     break;
        // case DivinityStats.ATTACK_SPEED:
        //     playerData.coefAttackSpeed += value;
        //     playerData.coefProjectileSpeed += value;
        //     break;
        // case DivinityStats.MOVE_SPEED:
        //     playerData.coefMoveSpeed += value;
        //     break;
        // default:
        //     break;

        // ...
        // ...
        // ...
    }
}
}

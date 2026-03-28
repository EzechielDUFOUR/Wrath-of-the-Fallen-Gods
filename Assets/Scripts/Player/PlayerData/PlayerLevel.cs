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
            ApplyLevelUpgradeBonus(DivinityManager.Instance.mainDivinity);

            // Dès que les 2 statues sont activées on assigne une secondaryDivinity : 
            // Si on l'assigne alors on a le bonus associé à la divinité pour chaque niveau
            if(DivinityManager.Instance.secondaryDivinity != null)
                ApplyLevelUpgradeBonus(DivinityManager.Instance.secondaryDivinity);

            GameEvents.Instance?.ChangeState(GameEvents.GameState.LevelUp); // on trigger l'event de levelup
        }
    }

    // Selon la divinité choisie, une stat spécifique s'up à chaque levelup
    private void ApplyLevelUpgradeBonus(DivinityData divinity)
    {
        float value = divinity.levelUpgradeValue;

        switch (divinity.levelUpgrade)
        {
            case Stats.HEALTH:
                playerData.coefHealth += value;
                break;
            case Stats.ATTACK_DAMAGE:
                playerData.coefDamage += value;
                break;
            case Stats.ATTACK_SPEED:
                playerData.coefAttackSpeed += value;
                break;
            case Stats.MOVE_SPEED:
                playerData.coefMoveSpeed += value;
                break;
            case Stats.REGENERATION:
                playerData.regenerationAmount += value;
                break;
            case Stats.ATTACK_RANGE:
                playerData.coefAttackRange += value;
                break;
            case Stats.AMOUNT:
                playerData.amount += value;
                break;
            case Stats.DURATION:
                playerData.duration += value;
                break;
            case Stats.CRIT_RATE:
                playerData.critRate += value;
                break;
            case Stats.DODGE_PROBABILITY:
                playerData.dodgeProbablity += value;
                break;
            case Stats.LUCK:
                playerData.luck += value;
                break;
            case Stats.ARMOR:
                playerData.armor += value;
                break;
            default:
                break;
        }
    }
}

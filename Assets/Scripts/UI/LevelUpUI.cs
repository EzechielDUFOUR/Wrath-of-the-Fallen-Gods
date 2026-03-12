using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class LevelUpUI : MonoBehaviour
{
    [SerializeField] private Transform player;
    [SerializeField] private GameObject levelUpMenu;
    [SerializeField] private UpgradeTable upgradesTable;
    [SerializeField] private TextMeshProUGUI option1, option2, option3;
    [SerializeField] private Button option1Btn, option2Btn, option3Btn;
    private List<UpgradeEntry> currentOptions;

    void Start()
    {
        levelUpMenu.SetActive(false);
    }

    void OnEnable()
    {
        GameEvents.Instance.OnStateChange += HandleStateChange;
    }

    void OnDisable()
    {
        GameEvents.Instance.OnStateChange -= HandleStateChange;
    }

    void HandleStateChange(GameEvents.GameState newState)
    {
        if(newState == GameEvents.GameState.LevelUp)
        {
            // On affiche le menu
            RollUpgrades();

            ShowUpgrades();
            levelUpMenu.SetActive(true);
        }
        else
        {
            levelUpMenu.SetActive(false);
        }
    }

    void RollUpgrades()
    {
        currentOptions = upgradesTable.RollUniqueOptions(3);
    }

    void ShowUpgrades()
    {
        option1.text = currentOptions[0].rarity + " " + currentOptions[0].entryName + " : " + currentOptions[0].description;
        option1Btn.onClick.RemoveAllListeners();
        option1Btn.onClick.AddListener(() => ApplyUpgrade(currentOptions[0]));

        option2.text = currentOptions[1].rarity + " " + currentOptions[1].entryName + " : " + currentOptions[1].description;
        option2Btn.onClick.RemoveAllListeners();
        option2Btn.onClick.AddListener(() => ApplyUpgrade(currentOptions[1]));

        option3.text = currentOptions[2].rarity + " " + currentOptions[2].entryName + " : " + currentOptions[2].description;
        option3Btn.onClick.RemoveAllListeners();
        option3Btn.onClick.AddListener(() => ApplyUpgrade(currentOptions[2]));

        // On affiche toutes les données de l'upgrade et on applique le bon upgrade au clic
    }

    public void ApplyUpgrade(UpgradeEntry upgrade)
    {
        // à faire : on roll une rarity à l'upgrade et selon la rarity on a un coef plus ou moins grand
        switch (upgrade.entryName)
        {
            case "AttackDamage" :
                PlayerData.Instance.coefDamage+=0.05f;
                break;
            case "AttackSpeed" :
                PlayerData.Instance.coefAttackSpeed+=0.1f;
                PlayerData.Instance.coefProjectileSpeed+=0.1f;
                break;
            case "MoveSpeed" :
                PlayerData.Instance.coefMoveSpeed+=0.1f;
                break;
            case "Health" :
                PlayerData.Instance.coefHealth+=0.05f;
                break;
            default:
                break;
        }

        switch (DivinityManager.Instance.mainDivinity.levelUpgrade)
        {
            case DivinityStats.HEALTH: 
                PlayerData.Instance.coefHealth += DivinityManager.Instance.mainDivinity.levelUpgradeValue;
                break;
            // case DivinityStats.REGENERATION:
            //     regenerationAmount += DivinityManager.Instance.mainDivinity.bonusValue;
            //     break;
            // case DivinityStats.ATTACK:
            //     coefDamage += DivinityManager.Instance.mainDivinity.bonusValue;
            //     break;
            // case DivinityStats.ATTACK_SPEED:
            //     coefAttackSpeed += DivinityManager.Instance.mainDivinity.bonusValue;
            //     break;
            // case DivinityStats.MOVE_SPEED:
            //     moveSpeed += DivinityManager.Instance.mainDivinity.bonusValue;
            //     break;
            // case DivinityStats.ATTACK_RANGE:
            //     coefAttackRange += DivinityManager.Instance.mainDivinity.bonusValue;
            //     break;
            // case DivinityStats.AMOUNT:
            //     amount += DivinityManager.Instance.mainDivinity.bonusValue;
            //     break;
            // case DivinityStats.DURATION:
            //     duration += DivinityManager.Instance.mainDivinity.bonusValue;
            //     break;
            // case DivinityStats.CRIT_RATE:
            //     critRate += DivinityManager.Instance.mainDivinity.bonusValue;
            //     break;
            // case DivinityStats.DODGE:
            //     dodgeProbablity += DivinityManager.Instance.mainDivinity.bonusValue;
            //     break;
            // case DivinityStats.LUCK:
            //     luck += DivinityManager.Instance.mainDivinity.bonusValue;
            //     break;
            // case DivinityStats.ARMOR:
            //     armor += DivinityManager.Instance.mainDivinity.bonusValue;
            //     break;
        }

        GameEvents.Instance.ChangeState(GameEvents.GameState.Gameplay);
    }
}

// Soit on est en GameState LevelUp et on affiche le menu ; soit on ne l'est pas et on ne l'affiche pas.


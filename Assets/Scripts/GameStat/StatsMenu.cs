using UnityEngine;
using TMPro;

public class StatsMenu : MonoBehaviour
{
    [Header("Panel Principal")]
    public GameObject statsPanel;

    [Header("Textes de l'UI")]
    [SerializeField] private TextMeshProUGUI regenText;
    [SerializeField] private TextMeshProUGUI attackText;
    [SerializeField] private TextMeshProUGUI moveSpeedText;
    [SerializeField] private TextMeshProUGUI attackSpeedText;
    [SerializeField] private TextMeshProUGUI attackRangeText;
    [SerializeField] private TextMeshProUGUI amountText;
    [SerializeField] private TextMeshProUGUI armorText;
    [SerializeField] private TextMeshProUGUI projectileSpeedText;
    [SerializeField] private TextMeshProUGUI jumpForceText;
    [SerializeField] private TextMeshProUGUI luckText;
    [SerializeField] private TextMeshProUGUI critRateText;
    [SerializeField] private TextMeshProUGUI critDamageText;
    [SerializeField] private TextMeshProUGUI dodgeText;

    [Header("Référence Minimap")]
    [SerializeField] private MinimapFollow MiniMapScript;
    
    private PlayerSetup player;

    void Awake()
    {
        player = GameManager.Instance.player;
    }
    



    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Tab))
        {
            statsPanel.SetActive(true);
            UpdateStatsUI();
            if (MiniMapScript != null) 
            {
                MiniMapScript.SetTabZoom(true);
            }
        }
        else if (Input.GetKeyUp(KeyCode.Tab))
        {
            statsPanel.SetActive(false);
            if (MiniMapScript != null) 
            {
                MiniMapScript.SetTabZoom(false);
            }
        }

        if(player == null) player = GameManager.Instance.player; 
    }

    void UpdateCamra(){}

    void UpdateStatsUI()
    {
        if(regenText != null) regenText.text = (PlayerData.Instance.maxHealth * PlayerData.Instance.coefHealth * PlayerData.Instance.regenerationAmount * PlayerData.Instance.coefRegeneration / player.GetComponent<PlayerPassiveRegeneration>().regenerationRate).ToString("F2") + "/s";
        if(attackText != null) attackText.text = (WeaponManager.Instance.equippedWeapon.attackDamage * PlayerData.Instance.coefDamage).ToString("F1");
        if(moveSpeedText != null) moveSpeedText.text = (PlayerData.Instance.moveSpeed * PlayerData.Instance.coefMoveSpeed).ToString("F1");
        if(attackSpeedText != null) attackSpeedText.text = (WeaponManager.Instance.equippedWeapon.attackSpeed * PlayerData.Instance.coefAttackSpeed).ToString("F1");
        
        float rangeValue = 0f;
        if (WeaponManager.Instance.equippedWeapon is RangeWeaponData rangeWeapon) rangeValue = rangeWeapon.attackRange * PlayerData.Instance.coefAttackRange;
        else if (WeaponManager.Instance.equippedWeapon is Aura aura) rangeValue = aura.AuraRadius * PlayerData.Instance.coefAttackRange;
        if(attackRangeText != null) attackRangeText.text = rangeValue.ToString("F1");

        if(amountText != null) amountText.text = (PlayerData.Instance.amount * PlayerData.Instance.coefAmount).ToString();
        if(armorText != null) armorText.text = (PlayerData.Instance.armor * PlayerData.Instance.coefArmor).ToString();

        float projectileSpeedValue = 0f;
        if(WeaponManager.Instance.equippedWeapon is RangeWeaponData rangeW) projectileSpeedValue = rangeW.projectileSpeed;
        if(projectileSpeedText != null) projectileSpeedText.text = projectileSpeedValue.ToString();
        
        if(jumpForceText != null) jumpForceText.text = PlayerData.Instance.jumpForce.ToString();
        if(luckText != null) luckText.text = (PlayerData.Instance.luck * PlayerData.Instance.coefLuck).ToString();
        if(critRateText != null) critRateText.text = (PlayerData.Instance.critRate * PlayerData.Instance.coefCritRate).ToString() + "%";
        if(critDamageText != null) critDamageText.text = (PlayerData.Instance.critDamage * PlayerData.Instance.critDamage).ToString() + "%";
        if(dodgeText != null) dodgeText.text = (PlayerData.Instance.dodgeProbablity * PlayerData.Instance.coefDodge).ToString() + "%";
    }
}
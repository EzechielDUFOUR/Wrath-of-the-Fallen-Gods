using UnityEngine;
using TMPro;
using System.Runtime.Serialization;

public class StatsMenu : MonoBehaviour
{
    [Header("Panel Principal")]
    public GameObject statsPanel;

    [Header("Textes de l'UI")]
    [SerializeField] private TextMeshProUGUI regenText;
    [SerializeField] private TextMeshProUGUI attackText;
    [SerializeField] private TextMeshProUGUI DPSText;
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
    private GameEvents.GameState currentState = GameEvents.GameState.Gameplay;

    void OnEnable() {if (GameEvents.Instance != null) GameEvents.Instance.OnStateChange += OnStateChange; }
    void OnDisable() {if (GameEvents.Instance != null) GameEvents.Instance.OnStateChange -= OnStateChange; }

    private void OnStateChange(GameEvents.GameState state) => currentState = state;

    void Awake()
    {
        player = GameManager.Instance.player;
    }

    void Update()
    {
        if(currentState != GameEvents.GameState.Gameplay) return;
        if (Input.GetKeyDown(KeyCode.Tab))
        {
            statsPanel.SetActive(true);
            UpdateStatsUI();
            if (QuestManager.Instance != null) QuestManager.Instance.OnStatsViewed();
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
        if(PlayerData.Instance == null) return;
        if(regenText != null) regenText.text = (PlayerData.Instance.maxHealth * PlayerData.Instance.coefHealth * PlayerData.Instance.regenerationAmount * PlayerData.Instance.coefRegeneration / player.GetComponent<PlayerPassiveRegeneration>().regenerationRate).ToString("0.##") + "/s";

        // Les DPS correspondent à : attackDamage * coef * (floorInt)(amount * coefAmount) / attackSpeed * coef
        if(DPSText != null) DPSText.text = (WeaponManager.Instance.equippedWeapon.attackDamage * PlayerData.Instance.coefDamage * Mathf.FloorToInt(PlayerData.Instance.amount * PlayerData.Instance.coefAmount)/ WeaponManager.Instance.equippedWeapon.attackSpeed * PlayerData.Instance.coefAttackSpeed).ToString("0.#") + "/s";
        
        if(attackText != null) attackText.text = (WeaponManager.Instance.equippedWeapon.attackDamage * PlayerData.Instance.coefDamage).ToString("0.#") + "/hit";
        if(moveSpeedText != null) moveSpeedText.text = (PlayerData.Instance.moveSpeed * PlayerData.Instance.coefMoveSpeed).ToString("0.#") + "m/s";

        if(attackSpeedText != null) attackSpeedText.text = (WeaponManager.Instance.equippedWeapon.attackSpeed * PlayerData.Instance.coefAttackSpeed).ToString("0.#") + "/s";
        
        float rangeValue = 0f;
        if (WeaponManager.Instance.equippedWeapon is RangeWeaponData rangeWeapon) rangeValue = rangeWeapon.attackRange * PlayerData.Instance.coefAttackRange;
        else if (WeaponManager.Instance.equippedWeapon is Aura aura) rangeValue = aura.AuraRadius * PlayerData.Instance.coefAttackRange * 0.5f;
        if(attackRangeText != null) attackRangeText.text = rangeValue.ToString("0.#") + "m";

        if(amountText != null) amountText.text = Mathf.Max(1, Mathf.FloorToInt(PlayerData.Instance.amount * PlayerData.Instance.coefAmount)).ToString("0.#");
        if(armorText != null) armorText.text = (PlayerData.Instance.armor * PlayerData.Instance.coefArmor * 100f).ToString("0.#") + "%";

        float projectileSpeedValue = 0f;
        if(WeaponManager.Instance.equippedWeapon is RangeWeaponData rangeW) projectileSpeedValue = rangeW.projectileSpeed;
        if(projectileSpeedText != null) projectileSpeedText.text = (projectileSpeedValue * PlayerData.Instance.coefProjectileSpeed).ToString("0.##") + "m/s";
        

        // on utilise h = v²/2g
        float g = Mathf.Abs(Physics.gravity.y);
        float jumpVelocity = PlayerData.Instance.jumpForce;
        float jumpHeight = jumpVelocity * jumpVelocity / (2f * g);
        if(jumpForceText != null) jumpForceText.text = jumpHeight.ToString("0.#") + "m";

        if(luckText != null) luckText.text = (PlayerData.Instance.luck * PlayerData.Instance.coefLuck).ToString("0.#");
        if(critRateText != null) critRateText.text = (PlayerData.Instance.critRate * PlayerData.Instance.coefCritRate * 100f).ToString("0.#") + "%";
        if(critDamageText != null) critDamageText.text = "x" + (PlayerData.Instance.critDamage * PlayerData.Instance.coefCritDamage).ToString("0.#");
        if(dodgeText != null) dodgeText.text = (Mathf.Min(PlayerData.Instance.dodgeProbablity * PlayerData.Instance.coefDodge, 0.9f) * 100f).ToString("0.#") + "%";
    // duration ?
    }
}
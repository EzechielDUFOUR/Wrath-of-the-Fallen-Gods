using System.Collections;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class LevelUpUI : MonoBehaviour
{
    // Multiplicateurs de bonus selon la rareté
    private static float[] rarityMultipliers = {1f, 1.2f, 1.5f, 2f, 3f, 1f};
    private static readonly Color32[] rarityColors = {
        new Color32(0xD7, 0xD7, 0xD7, 0xFF), // gray
        new Color32(0x3F, 0xFF, 0x00, 0xFF), // green
        new Color32(0x00, 0x87, 0xFF, 0xFF), // blue
        new Color32(0xBC, 0x00, 0xFF, 0xFF), // purple
        new Color32(0xFF, 0xC4, 0x00, 0xFF),  // yellow
        new Color32(0xFF, 0x00, 0x00, 0xFF) // red
    };

    public List<Sprite> spriteList;
    public List<Sprite> specificSpriteList;

    [Header("Reroll & Ban UI")]
    [SerializeField] private int maxRerolls = 3;
    [SerializeField] private int maxBans = 3;
    [SerializeField] private Button rerollButton;
    [SerializeField] private TextMeshProUGUI rerollText;
    [SerializeField] private Button[] banButtons; // 3 buttons, 1 for each card

    [SerializeField] private List<Stats> bannedStats = new List<Stats>();

    private int currentRerolls;
    private int currentBans;
    private bool hasBannedThisTurn = false;

    [SerializeField] private Image darkOverlay;

    [Header("Overlay Settings")]
    [SerializeField] private float overlayTargetAlpha = 0.8f;
    [SerializeField] private float overlayFadeDuration = 0.25f;

    private Coroutine overlayRoutine;

    [Header("Level Up Menu")]
    [SerializeField] private Transform player;
    [SerializeField] private GameObject levelUpMenu;
    [SerializeField] private UpgradeTable upgradesTable;
    [SerializeField] private TextMeshProUGUI name1, name2, name3, desc1, desc2, desc3, values1, values2, values3;
    [SerializeField] private UpgradeCard card1, card2, card3;
    private List<UpgradeEntry> currentOptions;

    void Start()
    {
        currentRerolls = maxRerolls;
        currentBans = maxBans;
        bannedStats.Clear();
        levelUpMenu.SetActive(false);
        darkOverlay.gameObject.SetActive(false);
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
        if (newState == GameEvents.GameState.LevelUp)
        {
            hasBannedThisTurn = false;
            RollUpgrades();
            levelUpMenu.SetActive(true);
            FadeOverlay(overlayTargetAlpha);
            ShowUpgrades();
            card1.PlayEntrance();
            card2.PlayEntrance();
            card3.PlayEntrance();
            UpdateRerollBanUI();
        }
        else
        {
            levelUpMenu.SetActive(false);
            FadeOverlay(0f);
        }
    }

    void RollUpgrades()
    {
        currentOptions = upgradesTable.RollUniqueOptions(3, bannedStats);
    }

    void ShowUpgrades()
    {
        for(int i = 0; i < currentOptions.Count; i++)
        {
            var upgrade = currentOptions[i];
            float multiplier = rarityMultipliers[(int)upgrade.rarity];
            float optionBonus = upgrade.baseMultiplier * multiplier;
            
            float before = 0f, after = 0f;

            string symbol = "%";

            Sprite sprite = null;

            if(upgrade.affectedStat == Stats.ATTACK_DAMAGE)
            {
                before = PlayerData.Instance.coefDamage;
                after = before + optionBonus;
                symbol="x";
                sprite = spriteList[0];
            }
            else if(upgrade.affectedStat == Stats.ATTACK_SPEED)
            {
                before = PlayerData.Instance.coefAttackSpeed;
                after = before + optionBonus;
                sprite = spriteList[1];
            }
            else if(upgrade.affectedStat == Stats.MOVE_SPEED)
            {
                before = PlayerData.Instance.coefMoveSpeed;
                after = before + optionBonus;
                sprite = spriteList[2];
            }
            else if(upgrade.affectedStat == Stats.HEALTH)
            {
                before = PlayerData.Instance.maxHealth * PlayerData.Instance.coefHealth;
                after = PlayerData.Instance.maxHealth * (PlayerData.Instance.coefHealth + optionBonus);
                symbol = "";
                sprite = spriteList[3];
            }
            else if(upgrade.affectedStat == Stats.AMOUNT)
            {
                before = PlayerData.Instance.amount * PlayerData.Instance.coefAmount;
                after = PlayerData.Instance.amount * (PlayerData.Instance.coefAmount + optionBonus);
                symbol = "";
                sprite = spriteList[4];
            }
            else if(upgrade.affectedStat == Stats.REGENERATION)
            {
                before = PlayerData.Instance.regenerationAmount * PlayerData.Instance.coefRegeneration;
                after = PlayerData.Instance.regenerationAmount * (PlayerData.Instance.coefRegeneration + optionBonus);
                symbol = "%";
                sprite = spriteList[5];
            }
            else if(upgrade.affectedStat == Stats.PROJECTILE_SPEED)
            {
                before = PlayerData.Instance.coefProjectileSpeed;
                after = before + optionBonus;
                sprite = spriteList[6];
            }
            else if(upgrade.affectedStat == Stats.ATTACK_RANGE)
            {
                before = PlayerData.Instance.coefAttackRange;
                after = before + optionBonus;
                sprite = spriteList[7];
            }
            else if(upgrade.affectedStat == Stats.CRIT_RATE)
            {
                before = PlayerData.Instance.critRate * PlayerData.Instance.coefCritRate;
                after = PlayerData.Instance.critRate * (PlayerData.Instance.coefCritRate + optionBonus);
                sprite = spriteList[8];
            }
            else if(upgrade.affectedStat == Stats.CRIT_DAMAGE)
            {
                before = PlayerData.Instance.critDamage * PlayerData.Instance.coefCritDamage;
                after = PlayerData.Instance.critDamage * (PlayerData.Instance.coefCritDamage + optionBonus);
                symbol = "x";
                sprite = spriteList[9];
            }
            else if(upgrade.affectedStat == Stats.DODGE_PROBABILITY)
            {
                before = PlayerData.Instance.dodgeProbablity * PlayerData.Instance.coefDodge;
                after = PlayerData.Instance.dodgeProbablity * (PlayerData.Instance.coefDodge + optionBonus);
                sprite = spriteList[10];
            }
            else if(upgrade.affectedStat == Stats.LUCK)
            {
                before = PlayerData.Instance.coefLuck * PlayerData.Instance.luck;
                after = PlayerData.Instance.luck * (PlayerData.Instance.coefLuck + optionBonus);
                symbol = "";
                sprite = spriteList[11];
            }
            else if(upgrade.affectedStat == Stats.ARMOR)
            {
                before = PlayerData.Instance.armor * PlayerData.Instance.coefArmor;
                after = PlayerData.Instance.armor * (PlayerData.Instance.coefArmor + optionBonus);
                sprite = spriteList[12];
            }
            else if(upgrade.affectedStat == Stats.JUMP_FORCE)
            {
                before = PlayerData.Instance.jumpForce;
                after = before + optionBonus;
                symbol = "";
                sprite = spriteList[13];
            }
            else if(upgrade.affectedStat == Stats.DURATION)
            {
                before = PlayerData.Instance.coefDuration;
                after = before + optionBonus;
                symbol = "";
                sprite = spriteList[14];
            }
            else if(upgrade.affectedStat == Stats.SPECIFIC_UPGRADE)
            {
                var weapon = WeaponManager.Instance.equippedWeapon;
                switch (weapon)
                {
                    case Shield shield :
                    {
                        upgrade.entryName = "Shield Rebounds";
                        upgrade.description = "Increases the maximum number of shield rebounds";
    
                        var thrownShield = shield.projectilePrefab.GetComponent<ThrownShield>();
                        float baseReboundsAmount = thrownShield != null ? thrownShield.GetReboundsAmount() : 0f;

                        before = baseReboundsAmount + shield.reboundsBonus - 1;
                        after = before + 1f;
                        symbol = "x";
                        sprite = specificSpriteList[0];
                        break;
                    }
                    case Bow bow :
                    {
                        upgrade.entryName = "Arrow Piercing"; 
                        upgrade.description = "Increases the number of enemies an arrow can pierce";
                        
                        var arrow = bow.projectilePrefab.GetComponent<Arrow>();
                        float basePiercedEnemies = arrow != null ? arrow.GetPiercedEnemies() : 0f;

                        before = basePiercedEnemies + bow.piercedBonus;
                        after = before + 1f;
                        symbol = "x";
                        sprite = specificSpriteList[1];
                        break;
                    }
                    case FireStaff staff :
                    {
                        upgrade.entryName = "Explosion Range";
                        upgrade.description = "Increases the fireball's explosion range";

                        var fireball = staff.projectilePrefab.GetComponent<Fireball>();
                        float baseRange = fireball != null ? fireball.GetExplosionRange() : 0f;

                        before = baseRange + staff.explosionRangeBonus;
                        after = before + 0.5f;
                        symbol = "";
                        sprite = specificSpriteList[2];
                        break;
                    }
                    case Sword sword :
                    {
                        upgrade.entryName = "Sword Bleeding";
                        upgrade.description = "Increases damage dealt by the bleed effect";

                        var swordSlash = sword.projectilePrefab.GetComponent<SwordSlash>();
                        float baseBleeding = swordSlash != null ? swordSlash.GetBleedingPercentage() : 0f;

                        before = baseBleeding + sword.bleedingBonus;
                        after = before + 0.05f;
                        symbol = "%";
                        sprite = specificSpriteList[3];
                        break;
                    }
                    case Club club :
                    {
                        upgrade.entryName = "Club Slowing";
                        upgrade.description = "Increases the slowing effect on hit";
                        var groundSlash = club.projectilePrefab.GetComponent<GroundSlash>();
                        float baseSlowing = groundSlash != null ? groundSlash.GetSlowingPercentage() : 0f;

                        before = baseSlowing + club.slowingBonus;
                        after = before + 0.025f;
                        symbol = "%";
                        sprite = specificSpriteList[4];
                        break;
                    }
                }
            }

            if (symbol == "%") {before*=100; after*=100;}

            if (i == 0)
            {
                name1.text = upgrade.entryName;
                desc1.text = upgrade.description;
                values1.text = $"{before.ToString("0.##")}{symbol} -> {after.ToString("0.##")}{symbol}";
                card1.SetCardColors(rarityColors[(int)upgrade.rarity]);
                card1.ChangeIcon(sprite);
            }
            else if (i == 1)
            {
                name2.text = upgrade.entryName;
                desc2.text = upgrade.description;
                values2.text = $"{before.ToString("0.##")}{symbol} -> {after.ToString("0.##")}{symbol}";
                card2.SetCardColors(rarityColors[(int)upgrade.rarity]);
                card2.ChangeIcon(sprite);
            }
            else if (i == 2)
            {
                name3.text = upgrade.entryName;
                desc3.text = upgrade.description;
                values3.text = $"{before.ToString("0.##")}{symbol} -> {after.ToString("0.##")}{symbol}";
                card3.SetCardColors(rarityColors[(int)upgrade.rarity]);
                card3.ChangeIcon(sprite);
            }
        }

        card1.OnCardClicked = null;
        card2.OnCardClicked = null;
        card3.OnCardClicked = null;

        card1.OnCardClicked += () => ApplyUpgrade(currentOptions[0]);
        card2.OnCardClicked += () => ApplyUpgrade(currentOptions[1]);
        card3.OnCardClicked += () => ApplyUpgrade(currentOptions[2]);
        // On affiche toutes les données de l'upgrade et on applique le bon upgrade au clic

        // Selon la divinité choisie, une stat spécifique s'up à chaque levelup
        // -> géré dans playerLevel.cs

    }

    // On applique l'upgrade avec le multiplicateur
    public void ApplyUpgrade(UpgradeEntry upgrade)
    {
        float multiplier = rarityMultipliers[(int)upgrade.rarity]; // le multiplier est au même index que la rareté
        
        switch (upgrade.affectedStat)
        {
            case Stats.ATTACK_DAMAGE:
                PlayerData.Instance.coefDamage += upgrade.baseMultiplier * multiplier;
                break;
            case Stats.ATTACK_SPEED:
                PlayerData.Instance.coefAttackSpeed += upgrade.baseMultiplier * multiplier;
                break;
            case Stats.MOVE_SPEED:
                PlayerData.Instance.coefMoveSpeed += upgrade.baseMultiplier * multiplier;
                break;
            case Stats.HEALTH:
                PlayerData.Instance.coefHealth += upgrade.baseMultiplier * multiplier;
                break;
            case Stats.REGENERATION: 
                PlayerData.Instance.coefRegeneration += upgrade.baseMultiplier * multiplier;
                break;
            case Stats.PROJECTILE_SPEED:
                PlayerData.Instance.coefProjectileSpeed += upgrade.baseMultiplier * multiplier;
                break;
            case Stats.ATTACK_RANGE: 
                PlayerData.Instance.coefAttackRange += upgrade.baseMultiplier * multiplier;
                break;
            case Stats.AMOUNT: 
                PlayerData.Instance.coefAmount += upgrade.baseMultiplier * multiplier;
                break;
            case Stats.DURATION: 
                PlayerData.Instance.coefDuration += upgrade.baseMultiplier * multiplier;
                break;
            case Stats.CRIT_RATE:
                PlayerData.Instance.coefCritRate += upgrade.baseMultiplier * multiplier;
                break;
            case Stats.CRIT_DAMAGE: 
                PlayerData.Instance.coefCritDamage += upgrade.baseMultiplier * multiplier;
                break;
            case Stats.DODGE_PROBABILITY:
                PlayerData.Instance.coefDodge += upgrade.baseMultiplier * multiplier;
                break;
            case Stats.LUCK:
                PlayerData.Instance.coefLuck += upgrade.baseMultiplier * multiplier;
                break;
            case Stats.ARMOR:
                PlayerData.Instance.coefArmor += upgrade.baseMultiplier * multiplier;
                break;
            case Stats.JUMP_FORCE:
                PlayerData.Instance.jumpForce += upgrade.baseMultiplier * multiplier;
                break;
            case Stats.SPECIFIC_UPGRADE:
                var weapon = WeaponManager.Instance.equippedWeapon;
                switch (weapon)
                {
                    case Shield shield:
                        shield.reboundsBonus += 1;
                        break;
                    case Bow bow:
                        bow.piercedBonus += 1;
                        break;
                    case FireStaff staff:
                        staff.explosionRangeBonus += 0.5f;
                        break;
                    case Sword sword:
                        sword.bleedingBonus += 0.05f;
                        break;
                    case Club club:
                        club.slowingBonus += 0.025f;
                        break;
                    default:
                        break;
                }
                break;
            default:
                break;
        }

        // Une fois qu'on a choisi notre carte à upgrade, on retourne en jeu
        GameEvents.Instance.ChangeState(GameEvents.GameState.Gameplay);
    }

    public void OnRerollClicked()
    {
        if (currentRerolls > 0)
        {
            currentRerolls--;
            hasBannedThisTurn = false;
            
            RollUpgrades();
            ShowUpgrades();
            
            card1.PlayEntrance();
            card2.PlayEntrance();
            card3.PlayEntrance();

            UpdateRerollBanUI();
        }
    }

    public void OnBanClicked(int cardIndex)
    {
        if (currentBans > 0 && !hasBannedThisTurn && cardIndex < currentOptions.Count)
        {
            hasBannedThisTurn = true;
            currentBans--;

            // On ajoute la stats à la liste des bannies
            bannedStats.Add(currentOptions[cardIndex].affectedStat);

            // On retourne la carte pour qu'elle devienne incliquable
            if (cardIndex == 0) card1.FlipCard();
            else if (cardIndex == 1) card2.FlipCard();
            else if (cardIndex == 2) card3.FlipCard();

            UpdateRerollBanUI();
        }
    }

    private void FadeOverlay(float targetAlpha)
    {
        if (overlayRoutine != null)
            StopCoroutine(overlayRoutine);

        overlayRoutine = StartCoroutine(FadeOverlayCoroutine(targetAlpha));
    }

    private IEnumerator FadeOverlayCoroutine(float targetAlpha)
    {
        darkOverlay.gameObject.SetActive(true);

        Color color = darkOverlay.color;
        float startAlpha = color.a;

        float elapsed = 0f;

        while (elapsed < overlayFadeDuration)
        {
            elapsed += Time.unscaledDeltaTime;

            float t = elapsed / overlayFadeDuration;

            color.a = Mathf.Lerp(startAlpha, targetAlpha, t);
            darkOverlay.color = color;

            yield return null;
        }

        color.a = targetAlpha;
        darkOverlay.color = color;

        if (Mathf.Approximately(targetAlpha, 0f))
        {
            darkOverlay.gameObject.SetActive(false);
        }
    }

    private void UpdateRerollBanUI()
    {
        if (rerollText != null) rerollText.text = $"Reroll : {currentRerolls}";
        if (rerollButton != null) rerollButton.interactable = (currentRerolls > 0);

        if (banButtons != null)
        {
            foreach (var btn in banButtons)
            {
                if (btn != null)
                {
                    btn.interactable = (currentBans > 0 && !hasBannedThisTurn);
                    
                    TextMeshProUGUI btnText = btn.GetComponentInChildren<TextMeshProUGUI>();
                    if (btnText != null)
                    {
                        btnText.text = $"Ban : {currentBans}";
                    }
                }
            }
        }
    }
}

// Soit on est en GameState LevelUp et on affiche le menu ; soit on ne l'est pas et on ne l'affiche pas.
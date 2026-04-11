using UnityEngine;

public class PlayerLevel : MonoBehaviour
{
    public PlayerData playerData;

    private int pendingLevelUps = 0;
    private bool waitingForUpgradeChoice = false;
    private bool reopenLevelUpRequested = false;

    public void IncreaseXP(int amount)
    {
        playerData.xpAmount += amount;
    }

    public int GetXPRequired(int level)
    {
        return Mathf.RoundToInt(5 * Mathf.Pow(1.25f, level));
    }

    public void LevelUp()
    {
        playerData.playerLevel++;
    }

    public void Awake()
    {
        playerData = GetComponent<PlayerData>();
    }

    private void OnEnable()
    {
        if (GameEvents.Instance != null)
            GameEvents.Instance.OnStateChange += HandleStateChange;
    }

    private void OnDisable()
    {
        if (GameEvents.Instance != null)
            GameEvents.Instance.OnStateChange -= HandleStateChange;
    }

    private void HandleStateChange(GameEvents.GameState newState)
    {
        // Un choix vient d'etre fait quand on revient en Gameplay
        if (newState != GameEvents.GameState.Gameplay || !waitingForUpgradeChoice)
            return;

        waitingForUpgradeChoice = false;
        pendingLevelUps = Mathf.Max(0, pendingLevelUps - 1);

        if (pendingLevelUps > 0)
            reopenLevelUpRequested = true;
    }

    public void Update()
    {
        // Evite une recursion d'event dans le callback de state
        if (reopenLevelUpRequested)
        {
            reopenLevelUpRequested = false;
            TryOpenLevelUpMenu();
            return;
        }

        // Tant que le menu est ouvert, on bloque les nouveaux triggers
        if (waitingForUpgradeChoice)
            return;

        QueueAllAvailableLevelUps();
        TryOpenLevelUpMenu();
    }

    // On gère de façon séquentielle les levelups ; on ne levelup pas plusieurs fois d'un coup.
    private void QueueAllAvailableLevelUps()
    {
        while (true)
        {
            int xpRequired = GetXPRequired(playerData.playerLevel);
            if (playerData.xpAmount < xpRequired)
                break;

            playerData.xpAmount -= xpRequired;
            LevelUp();
            ApplyLevelUpgradeBonus(DivinityManager.Instance.mainDivinity);

            if (DivinityManager.Instance.secondaryDivinity != null)
                ApplyLevelUpgradeBonus(DivinityManager.Instance.secondaryDivinity);

            pendingLevelUps++;
        }
    }

    private void TryOpenLevelUpMenu()
    {
        if (pendingLevelUps <= 0 || waitingForUpgradeChoice)
            return;

        waitingForUpgradeChoice = true;
        GameEvents.Instance?.ChangeState(GameEvents.GameState.LevelUp);
    }

    // Selon la divinite choisie, une stat specifique s'up a chaque levelup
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
            case Stats.ATTACK_RANGE:
                playerData.coefAttackRange += value;
                break;
            case Stats.REGENERATION:
                playerData.regenerationAmount += value;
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
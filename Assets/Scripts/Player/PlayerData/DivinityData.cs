using UnityEngine;

public enum DivinityStats
{
    HEALTH,
    REGENERATION,
    ATTACK,
    ATTACK_SPEED,
    MOVE_SPEED,
    ATTACK_RANGE,
    AMOUNT,
    DURATION,
    CRIT_RATE,
    DODGE,
    LUCK,
    ARMOR
}

[CreateAssetMenu(fileName = "Divinity", menuName = "Scriptable Objects/DivinityData")]



public class DivinityData : ScriptableObject
{
    public string divinityName;
    public DivinityStats bonus;
    public float bonusValue;
    public DivinityStats malus;
    public float malusValue;
    public DivinityStats levelUpgrade;
    public float levelUpgradeValue;
}

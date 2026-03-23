using UnityEngine;

public enum Stats
{
    HEALTH,
    REGENERATION,
    ATTACK_DAMAGE,
    ATTACK_SPEED,
    PROJECTILE_SPEED,
    MOVE_SPEED,
    ATTACK_RANGE,
    AMOUNT,
    DURATION,
    CRIT_RATE,
    CRIT_DAMAGE,
    DODGE_PROBABILITY,
    LUCK,
    ARMOR,
    JUMP_FORCE
}

[CreateAssetMenu(fileName = "Divinity", menuName = "Scriptable Objects/DivinityData")]

public class DivinityData : ScriptableObject
{
    public string divinityName;
    public Stats bonus;
    public float bonusValue;
    public Stats malus;
    public float malusValue;
    public Stats levelUpgrade;
    public float levelUpgradeValue;
}

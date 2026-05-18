using UnityEngine;
using System.ComponentModel;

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
    JUMP_FORCE,
    SPECIFIC_UPGRADE
}
 
public enum Divinity
{
    [Description("Dionysos")]
    DIONYSOS,
    [Description("Apollon")]
    APOLLON,
    [Description("Hermès")]
    HERMES,
    [Description("Zeus")]
    ZEUS,
    [Description("Athéna")]
    ATHENA,
    [Description("Arès")]
    ARES,
    [Description("Artémis")]
    ARTEMIS,
    [Description("Poséidon")]
    POSEIDON,
    [Description("Hadès")]
    HADES,
    [Description("Aphrodite")]
    APHRODITE,
    [Description("Héra")]
    HERA,
    [Description("Héphaïstos")]
    HEPHAISTOS,
}

[CreateAssetMenu(fileName = "Divinity", menuName = "Scriptable Objects/Data/DivinityData")]

public class DivinityData : ScriptableObject
{
    public Divinity divinityName;
    public string divinityApplication;
    public Color divinityColor;
    public Sprite divinityLogo;
    public Stats bonus;
    public float bonusValue;
    public Stats malus;
    public float malusValue;
    public Stats levelUpgrade;
    public float levelUpgradeValue;
    [TextArea(5, 15)]
    public string divinityDescription;
    public DivinityAbility ability;
}

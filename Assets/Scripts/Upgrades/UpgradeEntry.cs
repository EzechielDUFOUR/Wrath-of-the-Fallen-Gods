using UnityEngine;

[CreateAssetMenu(fileName = "UpgradeEntry", menuName = "Scriptable Objects/UpgradeEntry")]
public class UpgradeEntry : ScriptableObject
{
    public string entryName;
    public DivinityStats affectedStat;
    [TextArea] public string description;
    public float weight = 1f;
    public bool stackable = false;
    public float baseMultiplier;

    public Rarity rarity;
}

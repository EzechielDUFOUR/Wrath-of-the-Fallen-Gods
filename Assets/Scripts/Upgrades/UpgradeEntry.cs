using UnityEngine;

[CreateAssetMenu(fileName = "UpgradeEntry", menuName = "Scriptable Objects/Tables/UpgradeEntry")]
public class UpgradeEntry : ScriptableObject
{
    public string entryName;
    public Stats affectedStat;
    [TextArea] public string description;
    public float weight = 1f;
    public float baseMultiplier;

    public Rarity rarity;
}

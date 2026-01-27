using UnityEngine;

[CreateAssetMenu(fileName = "UpgradeEntry", menuName = "Scriptable Objects/UpgradeEntry")]
public class UpgradeEntry : ScriptableObject
{
    public string entryName;
    [TextArea] public string description;
    public float weight = 1f;
    public bool stackable = false;

    public int rarity;

    public virtual void Apply(Transform player)
    {
        
    }
}

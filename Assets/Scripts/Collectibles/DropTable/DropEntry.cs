using UnityEngine;

public enum DropType { XP, PowerUp, Upgrade}

[System.Serializable]
public class DropEntry
{
    public string name;
    public string description;
    public DropType type;
    public ItemData itemRef;

    public float weight = 1f;
    
    // public float chance = 1f;
    public int minAmount = 1;
    public int maxAmount = 1;
    public bool isGuaranteed = false;
}
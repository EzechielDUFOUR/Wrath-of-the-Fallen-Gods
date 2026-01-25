using UnityEngine;

[CreateAssetMenu(fileName = "HeartUpgradeEntry", menuName = "Scriptable Objects/HeartUpgrade")]
public class HeartUpgradeEntry : UpgradeEntry
{
    public int minHealthBoost = 10;
    public int maxHealthBoost = 30;

    public override void Apply(Transform player)
    {
        
    }
}

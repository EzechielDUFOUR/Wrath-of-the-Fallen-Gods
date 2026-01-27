using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "UpgradeTable", menuName = "Scriptable Objects/UpgradeTable")]
public class UpgradeTable : ScriptableObject
{
    public List<UpgradeEntry> entries;

    public List<UpgradeEntry> RollUniqueOptions(int count)
    {
        var results = new List<UpgradeEntry>();
        var pool = new List<UpgradeEntry>(entries);
        for(int i = 0; i < count; i++)
        {
            int idx = Random.Range(0, pool.Count);
            int rarity = Random.Range(0,5);
            pool[idx].rarity = rarity;
            results.Add(pool[idx]);
            pool.RemoveAt(idx);
        }
        return results;
    }
}

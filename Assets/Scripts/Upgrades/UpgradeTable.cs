using System.Collections.Generic;
using UnityEngine;

public enum Rarity
{
    Common = 0,
    Uncommon = 1,
    Rare = 2,
    Epic = 3,
    Legendary = 4,
    Weapon = 5
}

[CreateAssetMenu(fileName = "UpgradeTable", menuName = "Scriptable Objects/Tables/UpgradeTable")]
public class UpgradeTable : ScriptableObject
{
    // Probabilités des raretés
    private float[] rarityWeights = {55f, 25f, 12f, 6f, 2f};

    public List<UpgradeEntry> entries;

    public List<UpgradeEntry> RollUniqueOptions(int count, List<Stats> bannedStats = null)
    {
        var results = new List<UpgradeEntry>();
        var pool = new List<UpgradeEntry>();

        foreach (var entry in entries)
        {
            if (bannedStats == null || !bannedStats.Contains(entry.affectedStat))
            {
                pool.Add(entry);
            }
        }

        for(int i = 0; i < count; i++)
        {
            if (pool.Count == 0) break;

            int idx = Random.Range(0, pool.Count);
            if (pool[idx].affectedStat != Stats.SPECIFIC_UPGRADE){
                pool[idx].rarity = RollRarityWeighted();
            }
            else pool[idx].rarity = Rarity.Weapon;
            results.Add(pool[idx]);
            pool.RemoveAt(idx);
        }
        return results;
    }

    // On pick un nombre entre 0 et le total des weights
    // On parcourt les poids cumulés: la rareté correspond à la première tranche où le nombre tiré est inférieur au cumul
    // ex : si pick = 70, on tombe dans "Uncommon" (60+25=85), donc rareté = uncommon
    private Rarity RollRarityWeighted()
    {
        float total = 0f;
        float[] balancedWeights = GetBalancedWeights(PlayerData.Instance.luck * PlayerData.Instance.coefLuck);
        foreach(var w in balancedWeights)
        {
            total += w;
        }
        float pick = Random.Range(0f, total);
        float cumulative = 0f;
        for(int i = 0; i < balancedWeights.Length; i++)
        {
            cumulative += balancedWeights[i];
            if(pick < cumulative)
                return (Rarity)i;
                // On roll une valeur de rareté et on la cast pour obtenir le nom
        }
        return Rarity.Common;
    }

    private float[] GetBalancedWeights(float luck) {
        float[] weights = (float[])rarityWeights.Clone();
        
        for (int i = 0; i < weights.Length; i++) {
            weights[i] = weights[i] * Mathf.Pow(luck, i);
        }
        
        float total = 0;
        foreach (float w in weights) total += w;

        for (int i = 0; i < weights.Length; i++) {
            weights[i] = (weights[i] / total) * 100f;
        }

        return weights;
    }
}

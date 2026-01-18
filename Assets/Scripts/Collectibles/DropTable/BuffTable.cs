using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "BuffTable", menuName = "Scriptable Objects/BuffTable")]
public class BuffTable : ScriptableObject
{
    public List<DropEntry> buffs;
    public DropEntry Roll()
    {
        if(buffs == null || buffs.Count == 0)
            return null;

        float totalWeight = 0f;
        foreach (var buff in buffs)
            totalWeight += buff.weight;

        float pick = Random.Range(0f, totalWeight);
        float weightIndex = 0f;

        foreach(var buff in buffs)
        {
            weightIndex += buff.weight;
            if(weightIndex >= pick)
            {
                return buff;
            }
        }
        return null;
    }
}

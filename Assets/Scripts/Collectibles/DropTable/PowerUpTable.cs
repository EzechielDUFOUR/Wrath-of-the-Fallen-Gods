using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "PowerUpTable", menuName = "Scriptable Objects/Tables/PowerUpTable")]
public class PowerUpTable : ScriptableObject
{
    public List<DropEntry> PowerUps;
    public DropEntry Roll()
    {
        if(PowerUps == null || PowerUps.Count == 0)
            return null;

        float totalWeight = 0f;
        foreach (var powerUp in PowerUps)
            totalWeight += powerUp.weight;

        float pick = Random.Range(0f, totalWeight);
        float weightIndex = 0f;

        foreach(var powerUp in PowerUps)
        {
            weightIndex += powerUp.weight;
            if(weightIndex >= pick)
            {
                return powerUp;
            }
        }
        return null;
    }
}

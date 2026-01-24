using UnityEngine;
using System.Collections.Generic;
using UnityEditor.Search.Providers;

[CreateAssetMenu(fileName = "MobTable", menuName = "Scriptable Objects/MobTable")]
public class MobTable : ScriptableObject
{
    [System.Serializable]
    public class MobEntry
    {
        public EnemyData enemy;
        public float weight;
    }
    
    public List<MobEntry> entries; // Liste des mobs
    
    public GameObject Roll() // On return les drops, la quantité de drops étant aléatoire, selon maxDrops
    {
        // On additionne tous les poids
        float totalWeight = 0f;
        foreach(var entry in entries)  
            totalWeight += entry.weight;

        // Et on génère des drops selon le nombre aléatoire obtenu
        float pick = Random.Range(0f, totalWeight);
        float sum = 0f;
        foreach (var entry in entries)
        {
            sum += entry.weight;
            if(pick <= sum)
                return entry.enemy.enemyPrefab;
        }
        return entries[entries.Count-1].enemy.enemyPrefab;
    }
}

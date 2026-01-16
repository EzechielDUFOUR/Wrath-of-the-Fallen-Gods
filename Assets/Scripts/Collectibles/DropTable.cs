using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;

public struct DropResult
{
    public DropEntry entry;
    public int amount;

    public DropResult(DropEntry entry, int amount) // Constructeur
    {
        this.entry = entry;
        this.amount = amount;
    }
}

[CreateAssetMenu(fileName = "DropTable", menuName = "Scriptable Objects/DropTable")]

public class DropTable : ScriptableObject // Table des drops possibles
{
    public List<DropEntry> entries; // Liste des loots
    public int maxDrops; // Nombre maximum de drops

    public List<DropResult> dropResult = new List<DropResult>(); // Liste des loots qu'on aura pick lors du roll

    public void Roll() // On return les drops (nombre aléatoire)
    {
        int dropAmount = Random.Range(1, maxDrops + 1);
        dropResult.Clear();

        // On additionne tous les poids
        float totalWeight = GetTotalWeight();
        float pick = 0f;
        float weightIndex = 0f;
        // Et on génère des drops selon le nombre aléatoire obtenu
        for(int i = 0; i < dropAmount; i++)
        {
            pick = Random.Range(0f, totalWeight);
            // Puis on cherche le loot correspondant à l'index tiré au hasard
            for(int j = 0; j < entries.Count; j++)
            {
                weightIndex += entries[j].weight;
                if(weightIndex >= pick)
                {
                    dropResult.Add(new DropResult(entries[j], Random.Range(entries[j].minAmount, entries[j].maxAmount + 1)));
                    break;
                }

            }
            weightIndex = 0f;
        }
    }

    private float GetTotalWeight()
    {
        float total = 0f;
        for (int i = 0; i < entries.Count; i++)
        {
            total += entries[i].weight;
        }
        return total;
    }
}

// Optimiser

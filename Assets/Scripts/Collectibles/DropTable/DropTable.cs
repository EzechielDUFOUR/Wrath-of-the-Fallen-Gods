using System.Collections.Generic;
using UnityEngine;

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

[CreateAssetMenu(fileName = "DropTable", menuName = "Scriptable Objects/Tables/DropTable")]

// Gestion de drops random et garantis, à partir d'un lootpool (droptable)

public class DropTable : ScriptableObject // Table des drops possibles
{
    public List<DropEntry> entries; // Liste des loots
    public int minDrops;
    public int maxDrops; // Nombre maximum de drops non garantis
    public float powerUpChance = 0.035f;
    public PowerUpTable powerUpTable;

    public List<DropResult> dropResult = new List<DropResult>(); // Liste des loots qu'on return lors du roll

    public void Roll() // On return les drops, la quantité de drops étant aléatoire, selon maxDrops
    {
        int dropAmount = Random.Range(minDrops, maxDrops + 1);
        dropResult.Clear();

        // On additionne tous les poids
        float totalWeight = GetTotalWeight();
        float pick = 0f;

        // Et on génère des drops selon le nombre aléatoire obtenu
        for(int i = 0; i < dropAmount; i++)
        {
            pick = Random.Range(0f, totalWeight);
            
            // Puis on cherche le loot correspondant à l'index tiré au hasard
            AddRandomDrop(pick);
        }

        AddGuaranteedDrops(); // On ajoute ensuite tous les drops garantis

        // Puis on ajoute un powerUp
        if(Random.value < powerUpChance)
        {
            DropEntry powerUpEntry = powerUpTable.Roll();
            if(powerUpEntry != null)
                dropResult.Add(new DropResult(powerUpEntry, 1));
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

    private void AddRandomDrop(float pick) // On ajoute un drop aléatoire (on identifie juste l'entry correspondant au pick random pondéré)
    {
        float weightIndex = 0f;
        for(int j = 0; j < entries.Count; j++)
        {
            if (!entries[j].isGuaranteed)
            {
                weightIndex += entries[j].weight;
                if(weightIndex >= pick)
                {
                    AddToDropResult(entries[j]);
                    break;
                }
            }
        }
        weightIndex = 0f;
    }

    private void AddGuaranteedDrops() // On ajoute les drops garantis
    {
        for (int i = 0; i < entries.Count; i++)
        {
            if (entries[i].isGuaranteed)
            {
                AddToDropResult(entries[i]);
            }
        }
    }

    private void AddToDropResult(DropEntry drop) // On ajoute une quantité aléatoire d'un drop au result
    {
        dropResult.Add(new DropResult(drop, Random.Range(drop.minAmount, drop.maxAmount + 1)));
    }
}

using UnityEngine;
using System.Collections.Generic;

public class WeaponManager : MonoBehaviour
{
    public static WeaponManager Instance {get; private set;}
        
    [Header("Equipped Weapons")]
    public List<WeaponData> equippedWeapons = new List<WeaponData>(); // On crée une liste d'armes équipées. Chaque arme étant de type weaponData

        private void Awake()
        {
            if(Instance != null && Instance != this) // On vérifie si l'instance est unique. S'il y en a plusieurs on garde qu'une. Si y'en a pas on en crée.
            {
                Destroy(gameObject);
                return;
            }
            Instance = this;
            
            //DontDestroyOnLoad(gameObject)         // On verra si c'est utile 
        }

    public void AddWeapon(WeaponData weapon)
    {
        if (!equippedWeapons.Contains(weapon))
        {
            equippedWeapons.Add(weapon);
        }
    }

    public void RemoveWeapon(WeaponData weapon)
    {
        if (equippedWeapons.Contains(weapon))
        {
            equippedWeapons.Remove(weapon);
        }
    }
}

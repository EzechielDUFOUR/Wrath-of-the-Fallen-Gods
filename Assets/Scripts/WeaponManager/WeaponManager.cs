using UnityEngine;
using System.Collections.Generic;

public class WeaponManager : MonoBehaviour
{
    public static WeaponManager Instance {get; private set;}
        
    [Header("Equipped Weapon")]
    public WeaponData equippedWeapon;
    public GameData data;

        private void Awake()
        {
            if(Instance != null && Instance != this) // On vérifie si l'instance est unique. S'il y en a plusieurs on garde qu'une. Si y'en a pas on en crée.
            {
                Destroy(gameObject);
                return;
            }
            Instance = this;
            var weapon = data.selectedWeapon;
            equippedWeapon = weapon.GetComponent<WeaponDataContainer>().weaponData;
        }

    public void AddWeapon(WeaponData weapon)
    {
        equippedWeapon = weapon;
    }
}

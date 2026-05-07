using UnityEngine;
using System.Collections.Generic;

// PlayerShoot dit juste quand il faut tirer. Il délègue l'instanciation des balles à Attack, une méthode spécifique à l'arme équipée.

public class PlayerShoot : MonoBehaviour
{

    public Transform player;
    public Transform projectileParent;
    public LayerMask enemyLayer;
    public WeaponData equippedWeapon, temporaryEquippedWeapon;
    private float weaponTimer, temporaryWeaponTimer;
    [SerializeField] private Transform center;

    void Start()
    {
        equippedWeapon = WeaponManager.Instance.equippedWeapon;
        weaponTimer = 0f;
        if (equippedWeapon is Aura auraData) {
            auraData.InitAura(this.transform);
        }
    }

    void Update()
    { 
        // Arme équipée
        if(equippedWeapon == null) return;
        weaponTimer += Time.deltaTime;

        float interval = 1f / (equippedWeapon.attackSpeed * PlayerData.Instance.coefAttackSpeed);

        if(weaponTimer >= interval)
            if (equippedWeapon.Attack()) weaponTimer = 0f;

        // Arme temporaire d'hephaistos
        temporaryEquippedWeapon = WeaponManager.Instance.temporaryEquippedWeapon;
        if(temporaryEquippedWeapon == null) return;
        temporaryWeaponTimer += Time.deltaTime;
        
        float tempInterval = 1f / (temporaryEquippedWeapon.attackSpeed * PlayerData.Instance.coefAttackSpeed);
        
        if(temporaryWeaponTimer >= tempInterval)
            if(temporaryEquippedWeapon.Attack()) temporaryWeaponTimer = 0f;
    }
}
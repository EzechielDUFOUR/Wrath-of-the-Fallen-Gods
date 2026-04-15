using UnityEngine;
using System.Collections.Generic;

// PlayerShoot dit juste quand il faut tirer. Il délègue l'instanciation des balles à Attack, une méthode spécifique à l'arme équipée.

public class PlayerShoot : MonoBehaviour
{

    public Transform player;
    public Transform projectileParent;
    public LayerMask enemyLayer;
    public WeaponData equippedWeapon;
    private float weaponTimer;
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
        if(equippedWeapon == null)
            return;

        weaponTimer += Time.deltaTime;

        float interval = 1f / (equippedWeapon.attackSpeed * PlayerData.Instance.coefAttackSpeed);

        if(weaponTimer >= interval){
        
            equippedWeapon.Attack();
            weaponTimer = 0f;
        }
    }
}
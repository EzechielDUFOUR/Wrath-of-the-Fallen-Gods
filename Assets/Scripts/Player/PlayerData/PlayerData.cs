using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class PlayerData : MonoBehaviour
{
    public static PlayerData Instance {get; private set; }
    public int playerLevel = 0;
    public ulong xpAmount = 0;

    [Header("BaseStats")]
    public float jumpForce = 5;
    public float moveSpeed = 5;
    public float maxHealth = 10;
    public float regenerationAmount = 1f;
    public float critRate = 1f;
    public float critDamage = 1f;
    public float amount = 1;
    public float armor = 1f; // on prend moins de dégâts
    public float duration = 1f;
    public float luck = 1f;
    public float dodgeProbablity = 1f; // Au maximum à 90% dans playerHealth.cs
    // public List<EnchantEntry>() Enchants = new List<>();

    [Header("Coefs")]
    // coefs pour les upgrade
    public float coefMoveSpeed = 1f;
    public float coefHealth = 1f;
    public float coefRegeneration = 0.01f;
    public float coefCritRate = 0f;
    public float coefCritDamage = 1f;
    public float coefAmount = 1f;
    public float coefArmor = 0f;
    public float coefLuck = 1f;
    public float coefDodge = 0f;
    public float coefDamage = 1f;
    public float coefAttackSpeed = 1f;
    public float coefProjectileSpeed = 1f;
    public float coefAttackRange = 1f;
    public float coefDuration = 1f;
    
    private void Awake()
    {
        if(Instance != null && Instance)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;

        // Gestion du bonus défini par la divinité
        switch (DivinityManager.Instance.mainDivinity.bonus)
        {
            case Stats.HEALTH: 
                maxHealth += DivinityManager.Instance.mainDivinity.bonusValue;
                break;
            case Stats.REGENERATION:
                regenerationAmount += DivinityManager.Instance.mainDivinity.bonusValue;
                break;
            case Stats.ATTACK_DAMAGE:
                WeaponManager.Instance.equippedWeapon.attackDamage += DivinityManager.Instance.mainDivinity.bonusValue;
                break;
            case Stats.ATTACK_SPEED:
                WeaponManager.Instance.equippedWeapon.attackSpeed += DivinityManager.Instance.mainDivinity.bonusValue;
                break;
            case Stats.MOVE_SPEED:
                moveSpeed += DivinityManager.Instance.mainDivinity.bonusValue;
                break;
            case Stats.ATTACK_RANGE:
                WeaponManager.Instance.equippedWeapon.attackRange += DivinityManager.Instance.mainDivinity.bonusValue;
                break;
            case Stats.AMOUNT:
                amount += DivinityManager.Instance.mainDivinity.bonusValue;
                break;
            case Stats.DURATION:
                duration += DivinityManager.Instance.mainDivinity.bonusValue;
                break;
            case Stats.CRIT_RATE:
                critRate += DivinityManager.Instance.mainDivinity.bonusValue;
                break;
            case Stats.DODGE_PROBABILITY:
                dodgeProbablity += DivinityManager.Instance.mainDivinity.bonusValue;
                break;
            case Stats.LUCK:
                luck += DivinityManager.Instance.mainDivinity.bonusValue;
                break;
            case Stats.ARMOR:
                armor += DivinityManager.Instance.mainDivinity.bonusValue;
                break;
        }

        // Gestion du malus défini par la divinité
        switch (DivinityManager.Instance.mainDivinity.malus)
        {
            case Stats.HEALTH: 
                maxHealth -= DivinityManager.Instance.mainDivinity.malusValue;
                break;
            case Stats.REGENERATION:
                regenerationAmount -= DivinityManager.Instance.mainDivinity.malusValue;
                break;
            case Stats.ATTACK_DAMAGE:
                WeaponManager.Instance.equippedWeapon.attackDamage -= DivinityManager.Instance.mainDivinity.malusValue;
                break;
            case Stats.ATTACK_SPEED:
                WeaponManager.Instance.equippedWeapon.attackSpeed -= DivinityManager.Instance.mainDivinity.malusValue;
                break;
            case Stats.MOVE_SPEED:
                moveSpeed -= DivinityManager.Instance.mainDivinity.malusValue;
                break;
            case Stats.ATTACK_RANGE:
                WeaponManager.Instance.equippedWeapon.attackRange -= DivinityManager.Instance.mainDivinity.malusValue;
                break;
            case Stats.AMOUNT:
                amount -= DivinityManager.Instance.mainDivinity.malusValue;
                break;
            case Stats.DURATION:
                duration -= DivinityManager.Instance.mainDivinity.malusValue;
                break;
            case Stats.CRIT_RATE:
                critRate -= DivinityManager.Instance.mainDivinity.malusValue;
                break;
            case Stats.DODGE_PROBABILITY:
                dodgeProbablity -= DivinityManager.Instance.mainDivinity.malusValue;
                break;
            case Stats.LUCK:
                luck -= DivinityManager.Instance.mainDivinity.malusValue;
                break;
            case Stats.ARMOR:
                armor -= DivinityManager.Instance.mainDivinity.malusValue;
                break;
        }
    }
}

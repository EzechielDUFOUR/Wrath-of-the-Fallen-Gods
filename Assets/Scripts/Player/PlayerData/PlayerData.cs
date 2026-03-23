using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class PlayerData : MonoBehaviour
{
    public static PlayerData Instance {get; private set; }
    public int playerLevel = 0;
    public int xpAmount = 0;
    public float jumpForce = 5;
    public float moveSpeed = 5;
    public float maxHealth = 10;

    // pas encore appliqués
    public float regenerationAmount = 0.1f;
    public float critRate = 1f;
    public float critDamage = 1.5f;
    public float amount = 1;
    public float armor = 0f; // on prend moins de dégâts
    // public List<EnchantEntry>() Enchants = new List<>();
    public float duration = 0f;
    public float luck = 0f;
    public float dodgeProbablity = 0f;


    // coefs pour les upgrade
    public float coefHealth = 1f;
    public float coefDamage = 1f;
    public float coefAttackSpeed = 1f;
    public float coefMoveSpeed = 1f;
    public float coefProjectileSpeed = 1f;
    // pas encore appliqués
    public float coefAttackRange = 1f;
    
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
                coefDamage += DivinityManager.Instance.mainDivinity.bonusValue;
                break;
            case Stats.ATTACK_SPEED:
                coefAttackSpeed += DivinityManager.Instance.mainDivinity.bonusValue;
                break;
            case Stats.MOVE_SPEED:
                moveSpeed += DivinityManager.Instance.mainDivinity.bonusValue;
                break;
            case Stats.ATTACK_RANGE:
                coefAttackRange += DivinityManager.Instance.mainDivinity.bonusValue;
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
                coefDamage -= DivinityManager.Instance.mainDivinity.malusValue;
                break;
            case Stats.ATTACK_SPEED:
                coefAttackSpeed -= DivinityManager.Instance.mainDivinity.malusValue;
                break;
            case Stats.MOVE_SPEED:
                moveSpeed -= DivinityManager.Instance.mainDivinity.malusValue;
                break;
            case Stats.ATTACK_RANGE:
                coefAttackRange -= DivinityManager.Instance.mainDivinity.malusValue;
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

    public void Start()
    {

    }
}

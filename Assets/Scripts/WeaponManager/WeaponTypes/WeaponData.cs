using UnityEngine;

public enum WeaponType
{
    RANGE,
    CONTACT
}

[CreateAssetMenu(fileName = "WeaponData", menuName = "Scriptable Objects/WeaponData")]

public abstract class WeaponData : ScriptableObject
{
    public string weaponName;
    //public WeaponType weaponType;

    [Header("Combat")]
    public float attackDamage;
    public float attackSpeed;
    public LayerMask enemyLayer;

    public abstract void Attack();
    // public float attackRange;
    // public float projectileSpeed;

    //[Header("Projectile")]
    //public GameObject projectilePrefab;
}
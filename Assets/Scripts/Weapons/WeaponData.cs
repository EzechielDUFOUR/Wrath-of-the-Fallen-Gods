using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "WeaponData", menuName = "Scriptable Objects/WeaponData")]
public class WeaponData : ScriptableObject
{
    public string weaponName;

    [Header("Combat")]
    public float attackDamage;
    public float attackSpeed;
    public float attackRange;
    public float bulletSpeed;

    [Header("Projectile")]
    public GameObject bulletPrefab;
}

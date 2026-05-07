using UnityEngine;

public abstract class Projectile : MonoBehaviour
{
    public virtual void ClearInitialTarget(){}
    public Transform target;
    public float speed, attackRange, damage;
    public bool isCritical;
    
    public WeaponData sourceWeapon;
}

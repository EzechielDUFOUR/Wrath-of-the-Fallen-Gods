using UnityEngine;
using System.Collections.Generic;

[CreateAssetMenu(fileName = "Sword", menuName = "Scriptable Objects/Sword")]
public class Sword : MeleeWeaponData
{
    [SerializeField] private Transform hitboxTransform;
    [SerializeField] private Vector3 hitboxSize;

    public List<Transform> EnemiesToDamage()
    {
        List<Transform> enemies = new List<Transform>();
        Collider[] results = Physics.OverlapBox(
            hitboxTransform.position,
            hitboxSize * 0.5f,
            hitboxTransform.rotation,
            enemyLayer
        );
        foreach (Collider enemy in results)
        {
            enemies.Add(enemy.transform);
        }
        return enemies;
    }

    public override void Attack()
    {
        var enemies = EnemiesToDamage();
        foreach (Transform enemy in enemies)
        {
            enemy.GetComponent<EnemyHealth>()?.TakeDamage(attackDamage * PlayerData.Instance.coefDamage);
        }
    }
}

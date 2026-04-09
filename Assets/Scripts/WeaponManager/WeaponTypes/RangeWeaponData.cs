using UnityEngine;
using System.Collections.Generic;

public abstract class RangeWeaponData : WeaponData
{
    public float attackRange;
    public float projectileSpeed;

    public void Shoot(Transform target, Transform projectileParent_, GameObject projectilePrefab_)
    {
        PlayerSetup player = GameManager.Instance.player;
        Transform center = player.centerPoint;
        if (target == null) return;

        Vector3 spawnPos = center.position;
        Vector3 direction = (target.position - center.position).normalized;
        Quaternion rotation = Quaternion.LookRotation(direction);
        GameObject projectileGO = Instantiate(projectilePrefab_, spawnPos, rotation, projectileParent_);

        // On définit toutes les variables du projectile instancié
        Projectile projectileScript = projectileGO.GetComponent<Projectile>();
        if (projectileScript == null) return;

        EnemyHealth enemyHealthScript = target.GetComponent<EnemyHealth>();
        projectileScript.target = target;
        projectileScript.speed = projectileSpeed;
        projectileScript.damage = attackDamage * PlayerData.Instance.coefDamage;
        projectileScript.attackRange = attackRange;

        if (Random.Range(0f, 100) <= PlayerData.Instance.critRate * PlayerData.Instance.coefCritRate * 100)
        {
            projectileScript.damage *= PlayerData.Instance.critDamage * PlayerData.Instance.coefCritDamage;
        }

        // On reserve le montant reel de degats (crit inclus si present)
        if (enemyHealthScript != null)
        {
            enemyHealthScript.RegisterProjectile(projectileScript, projectileScript.damage);
        }
    }
}
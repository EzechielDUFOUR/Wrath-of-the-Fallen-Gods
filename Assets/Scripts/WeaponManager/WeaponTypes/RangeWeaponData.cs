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

        Collider col = target.GetComponent<Collider>();
        Vector3 aimPos = (col != null) ? col.bounds.center : target.position;

        if(col != null) aimPos = col.bounds.center;
        else aimPos = target.position;
        Vector3 direction = (aimPos - center.position).normalized; // on vise le centre du mob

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
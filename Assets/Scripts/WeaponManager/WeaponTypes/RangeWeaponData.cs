using UnityEngine;
using System.Collections.Generic;
using UnityEngine.VFX;

public abstract class RangeWeaponData : WeaponData
{
    public float projectileSpeed;

    public void Shoot(Transform target, Transform projectileParent_, GameObject projectilePrefab_, bool needToReserveDamages, bool groundSpawn)
    {
        PlayerSetup player = GameManager.Instance.player;
        Transform center = player.centerPoint;
        if (target == null) return;

        Vector3 spawnPos = center.position;
        if (groundSpawn) spawnPos.y -= 1;
        Vector3 direction = (target.position - center.position).normalized;
        Quaternion rotation = Quaternion.LookRotation(direction);
        GameObject projectileGO = Instantiate(projectilePrefab_, spawnPos, rotation, projectileParent_);

        var vfx = projectileGO.GetComponentInChildren<VisualEffect>();
        if (vfx != null) {
            float distance = attackRange * PlayerData.Instance.coefAttackRange;
            float effectiveSpeed = projectileSpeed * PlayerData.Instance.coefProjectileSpeed;
            float lifetime = effectiveSpeed > 0f ? distance / effectiveSpeed : 0.1f;
            lifetime = Mathf.Max(0.01f, lifetime);
            vfx.SetFloat("lifetime", lifetime);
            vfx.Reinit();
            vfx.Play();
        }

        // On définit toutes les variables du projectile instancié
        Projectile projectileScript = projectileGO.GetComponent<Projectile>();
        if (projectileScript == null) return;
        projectileScript.sourceWeapon = this;

        projectileScript.target = target;
        projectileScript.speed = projectileSpeed;
        projectileScript.damage = attackDamage * PlayerData.Instance.coefDamage;
        projectileScript.attackRange = attackRange;

        bool crit = Random.Range(0f, 100f) <= PlayerData.Instance.critRate * PlayerData.Instance.coefCritRate * 100f;
        projectileScript.isCritical = crit;
        if (crit) 
            projectileScript.damage *= PlayerData.Instance.critDamage * PlayerData.Instance.coefCritDamage;

        // On reserve le montant reel de degats (crit inclus si present)
        if (needToReserveDamages){
            EnemyHealth enemyHealthScript = target.GetComponent<EnemyHealth>();
            if (enemyHealthScript != null)
            {
                enemyHealthScript.RegisterProjectile(projectileScript, projectileScript.damage);
            }
            BossHealth bossHealthScript = target.GetComponent<BossHealth>();
            if(bossHealthScript != null)
            {
                bossHealthScript.RegisterProjectile(projectileScript, projectileScript.damage);
            }
        }
    }

    public void ShootInDirection(Vector3 direction, Transform projectileParent_, GameObject projectilePrefab_, bool groundSpawn)
    {
        PlayerSetup player = GameManager.Instance.player;
        Transform center = player.centerPoint;

        Vector3 spawnPos = center.position;
        if (groundSpawn) spawnPos.y -= 1;

        // On utilise la direction passée en paramètre au lieu de la cible
        Quaternion rotation = Quaternion.LookRotation(direction.normalized);
        GameObject projectileGO = Instantiate(projectilePrefab_, spawnPos, rotation, projectileParent_);

        var vfx = projectileGO.GetComponentInChildren<VisualEffect>();
        if (vfx != null) {
            float distance = attackRange * PlayerData.Instance.coefAttackRange;
            float effectiveSpeed = projectileSpeed * PlayerData.Instance.coefProjectileSpeed;
            float lifetime = effectiveSpeed > 0f ? distance / effectiveSpeed : 0.1f;
            vfx.SetFloat("lifetime", lifetime);
            vfx.Reinit();
            vfx.Play();
        }

        Projectile projectileScript = projectileGO.GetComponent<Projectile>();
        if (projectileScript == null) return;
        
        projectileScript.target = null; // Pas de cible fixe
        projectileScript.sourceWeapon = this;
        projectileScript.speed = projectileSpeed;
        projectileScript.damage = attackDamage * PlayerData.Instance.coefDamage;
        projectileScript.attackRange = attackRange;
        
        bool crit = Random.Range(0f, 100f) <= PlayerData.Instance.critRate * PlayerData.Instance.coefCritRate * 100f;
        projectileScript.isCritical = crit;
        if (crit)
            projectileScript.damage *= PlayerData.Instance.critDamage * PlayerData.Instance.coefCritDamage;
        
    }
}
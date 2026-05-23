using UnityEngine;
using System.Collections.Generic;

[CreateAssetMenu(fileName = "Club", menuName = "Scriptable Objects/Weapons/Club")]
public class Club : RangeWeaponData
{
    public GameObject projectilePrefab;
    public float slowingBonus;

    public override bool Attack()
    {
        PlayerSetup player = GameManager.Instance.player;
        Transform center = player.centerPoint;
        
        if (projectileParent == null)
            projectileParent = new GameObject("ProjectilesContainer").transform;

        // Trouver la cible la plus proche pour orienter le "cercle" de tirs
        List<Transform> targets = FindClosestEnemies(attackRange * PlayerData.Instance.coefAttackRange, center, 1);
        
        Vector3 referenceDir;
        if (targets != null && targets.Count > 0 && targets[0] != null)
        {
            referenceDir = (targets[0].position - center.position).normalized;
        }
        else
        {
            return false;
        }

        // Calcul de l'angle de base en degrés
        float baseAngle = Mathf.Atan2(referenceDir.x, referenceDir.z) * Mathf.Rad2Deg;

        // Nombre de tirs (n)
        int slashAmount = Mathf.Max(1, (int)(PlayerData.Instance.amount * PlayerData.Instance.coefAmount));

        for (int i = 0; i < slashAmount; i++)
        {
            // Division du cercle par n : 0, 360/n, 720/n...
            float angle = baseAngle + (i * (360f / slashAmount));
            float rad = angle * Mathf.Deg2Rad;

            // On recrée le vecteur directionnel sur le plan XZ
            Vector3 shootDir = new Vector3(Mathf.Sin(rad), 0, Mathf.Cos(rad));

            ShootInDirection(shootDir, projectileParent, projectilePrefab, true);
        }
        return true;
    }
}

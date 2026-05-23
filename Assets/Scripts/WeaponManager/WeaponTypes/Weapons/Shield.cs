using UnityEngine;
using System.Collections.Generic;

[CreateAssetMenu(fileName = "Shield", menuName = "Scriptable Objects/Weapons/Shield")]
public class Shield : RangeWeaponData
{
    public GameObject projectilePrefab;
    public int reboundsBonus;

    public override bool Attack()
    {
        PlayerSetup player = GameManager.Instance.player;
        Transform center = player.centerPoint;
        List<Transform> targets = FindClosestEnemies(attackRange * PlayerData.Instance.coefAttackRange, center, (int)(PlayerData.Instance.amount * PlayerData.Instance.coefAmount));
        
        if (projectileParent == null)
        {
            var container = new GameObject("ProjectilesContainer");
            projectileParent = container.transform;
        }

        if (targets == null || targets.Count == 0 || targets[0] == null)
        {
            return false; 
        }

        foreach(Transform t in targets)
        {
            Shoot(t, projectileParent, projectilePrefab, true, false);
        }
        return true;
    }
}
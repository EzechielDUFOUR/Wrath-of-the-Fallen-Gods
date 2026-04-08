using UnityEngine;
using System.Collections.Generic;

[CreateAssetMenu(fileName = "Shield", menuName = "Scriptable Objects/Shield")]
public class Shield : RangeWeaponData
{
    public GameObject projectilePrefab;
    private Transform projectileParent;

    public override void Attack()
    {
        PlayerSetup player = GameManager.Instance.player;
        Transform center = player.centerPoint;
        List<Transform> targets = FindClosestEnemies(attackRange, center, (int)(PlayerData.Instance.amount * PlayerData.Instance.coefAmount));
        
        if (projectileParent == null)
        {
            var container = new GameObject("ProjectilesContainer");
            projectileParent = container.transform;
        }

        foreach(Transform t in targets)
        {
            Shoot(t, projectileParent, projectilePrefab);
        }
    }
}

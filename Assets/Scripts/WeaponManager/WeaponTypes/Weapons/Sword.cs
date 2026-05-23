using UnityEngine;
using System.Collections;
using System.Collections.Generic;

[CreateAssetMenu(fileName = "Sword", menuName = "Scriptable Objects/Weapons/Sword")]
public class Sword : RangeWeaponData
{
    public GameObject projectilePrefab;
    private float delayBetweenSlashing = .05f;
    public float bleedingBonus = 0f;

    public override bool Attack()
    {
        PlayerSetup player = GameManager.Instance.player;
        Transform center = player.centerPoint;
        
        if (projectileParent == null)
            projectileParent = new GameObject("ProjectilesContainer").transform;

        List<Transform> targets = FindClosestEnemies(attackRange * PlayerData.Instance.coefAttackRange, center, 1);
        
        if (targets != null && targets.Count > 0 && targets[0] != null)
        {
            Vector3 shootDir = (targets[0].GetComponent<Collider>().bounds.center - center.position).normalized;
            int slashAmount = Mathf.Max(1, (int)(PlayerData.Instance.amount * PlayerData.Instance.coefAmount));

            // On demande au joueur (qui est un MonoBehaviour) de lancer la séquence
            player.StartCoroutine(ExecuteSlashSequence(slashAmount, shootDir));
            
            return true; // L'attaque est validée, le cooldown global commence
        }

        return false;
    }

    private IEnumerator ExecuteSlashSequence(int amount, Vector3 direction)
    {
        for (int i = 0; i < amount; i++)
        {
            // On tire un slash
            ShootInDirection(direction, projectileParent, projectilePrefab, false);
            
            // On attend un tout petit peu avant le prochain
            if (i < amount - 1) // Pas besoin d'attendre après le dernier tir
            {
                yield return new WaitForSeconds(delayBetweenSlashing);
            }
        }
    }
}

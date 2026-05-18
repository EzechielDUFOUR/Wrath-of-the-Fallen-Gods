using UnityEngine;
using System.Collections.Generic;

[CreateAssetMenu(fileName = "BossData", menuName = "Scriptable Objects/Boss/BossData")]
public class BossData : ScriptableObject
{
    public string bossName;
    public GameObject bossPrefab;
    public List<BossAttack> bossAttacks;

    [Header("Stats")]
    public float maxHealth;
    public float moveSpeed;
    public float enemyDamage;

    [Header("Cooldowns")]

    public float minAttackCooldown, maxAttackCooldown;
}

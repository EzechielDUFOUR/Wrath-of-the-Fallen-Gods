using UnityEngine;
using System.Collections.Generic;

[System.Serializable]
public class BossPhase
{
    public float healthPercent;
    public BossAttack newAttack;
    public string bossName;
}

[CreateAssetMenu(fileName = "BossData", menuName = "Scriptable Objects/Boss/BossData")]

public class BossData : ScriptableObject
{
    public string bossName;
    public GameObject bossPrefab;

    [Header("Stats")]
    public float maxHealth;
    public float moveSpeed;
    public float enemyDamage;

    [Header("Cooldowns")]
    public float minAttackCooldown, maxAttackCooldown;

    [Header("Phases")]
    // IMPERATIVEMENT PAR ORDRE CROISSANT
    public List<BossPhase> phases;
}

using UnityEngine;
using System.Collections;

public abstract class BossAttack : ScriptableObject
{
    public float damage;
    public float range;
    public float radius;
    public string animationTriggerName;

    public float weight;
    public abstract IEnumerator UseAttack(MonoBehaviour runner);
}

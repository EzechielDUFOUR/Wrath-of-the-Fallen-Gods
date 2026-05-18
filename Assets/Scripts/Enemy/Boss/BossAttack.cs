using UnityEngine;
using System.Collections;

public abstract class BossAttack : ScriptableObject
{
    public float damage;
    public float range;
    public float radius;

    // champ pour vfx ?
    public abstract IEnumerator UseAttack(MonoBehaviour runner);
}

using UnityEngine;

[CreateAssetMenu(fileName = "BossAttack", menuName = "Scriptable Objects/Boss/BossAttack")]
public class BossAttack : ScriptableObject
{
    public float damage;
    public float range;
    public float radius;

    public Transform prefab;

    // champ pour vfx ?
}

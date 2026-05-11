using System.Collections;
using UnityEngine;

public abstract class DivinityAbility : ScriptableObject
{
    public float cooldown;
    public float duration;

    public abstract IEnumerator UseAbility(MonoBehaviour runner);
}

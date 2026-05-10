using System.Collections;
using UnityEngine;

public abstract class DivinityAbility : ScriptableObject
{
    public float cooldown;

    public abstract IEnumerator UseAbility(MonoBehaviour runner);
}

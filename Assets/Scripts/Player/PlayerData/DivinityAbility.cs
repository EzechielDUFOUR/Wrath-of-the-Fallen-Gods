using UnityEngine;

public abstract class DivinityAbility : ScriptableObject
{
    public float cooldown;

    public abstract void UseAbility();
}

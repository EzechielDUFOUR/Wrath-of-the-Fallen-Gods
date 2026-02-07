using UnityEngine;
using System.Collections.Generic;

public enum EffectCategory
{
    Tick,
    Permanent
}
public struct EffectTypeStruct
{
    public EffectType effectType;
    public float tickTimer;
    public float tickDuration;
    public float effectTickDamage;
    public float effectDuration;
    public EffectCategory category;

    public EffectTypeStruct(EffectType effectType, float tickDuration, float effectTickDamage, float effectDuration, EffectCategory category)
    {
        this.effectType = effectType;
        this.tickTimer = 0f;
        this.tickDuration = tickDuration;
        this.effectTickDamage = effectTickDamage;
        this.effectDuration = effectDuration;
        this.category = category;
    }
}

public class EnemyStatusManager : MonoBehaviour
{
    [SerializeField] private List<EffectTypeStruct> currentTypes = new List<EffectTypeStruct>();


    void Update()
    {
        if(currentTypes.Count == 0)
            return;

        for(int i = 0; i < currentTypes.Count; i++)
        {
            var type = currentTypes[i];
            type.effectDuration -= Time.deltaTime;
            type.tickTimer += Time.deltaTime;

            if(type.effectDuration <= 0f)
            {
                ResetStatus(type);
                continue;
            }

            if(type.category == EffectCategory.Tick)
            {
                if(type.tickTimer >= type.tickDuration)
                {
                    GetComponent<EnemyHealth>().TakeDamage(type.effectTickDamage);
                    type.tickTimer = 0f;
                }
            }
            currentTypes[i] = type;
        }
    }

    public void ApplyStatus(EffectType type, float duration, float value, float interval, EffectCategory category)
    {
        currentTypes.Add(new EffectTypeStruct(type, interval, value, duration, category));
    }

    public void ResetStatus(EffectTypeStruct type)
    {
        currentTypes.Remove(type);
    }
}

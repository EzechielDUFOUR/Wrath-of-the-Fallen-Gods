using UnityEngine;

public class EnemyStatusManager : MonoBehaviour
{
    [SerializeField] private EffectType currentType = EffectType.None;
    private float tickTimer = 0f;
    private float tickDuration = 1f;
    private float effectTickDamage = 10f;
    private float effectDuration = 0f;

    void Update()
    {
        if(currentType == EffectType.None)
            return;

        effectDuration -= Time.deltaTime;
        tickTimer += Time.deltaTime;

        if(effectDuration <= 0f)
        {
            ResetStatus();
            return;
        }
        
        switch(currentType)
        {
            case EffectType.Burn:
                if(tickTimer >= tickDuration)
                {
                    GetComponent<EnemyHealth>().TakeDamage(effectTickDamage);
                    tickTimer = 0f;
                }
                break;
            default:
                break;
        }
    }

    public void ApplyStatus(EffectType type, float duration, float value, float interval)
    {
        currentType = type;
        effectDuration = duration;
        effectTickDamage = value;
        tickDuration = interval;
        tickTimer = 0f;
    }

    public void ResetStatus()
    {
        currentType = EffectType.None;
        effectDuration = 0f;
        effectTickDamage = 0f;
        tickDuration = 1f;
        tickTimer = 0f;
    }
}

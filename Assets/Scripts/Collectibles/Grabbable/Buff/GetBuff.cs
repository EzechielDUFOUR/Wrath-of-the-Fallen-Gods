using UnityEngine;

public class GetBuff : MonoBehaviour
{
    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            if(CompareTag("Magnet"))
                PowerupEventBus.Instance.TriggerEvent(PowerupType.PowerupTypes.Magnet);
            if(CompareTag("JumpBoost"))
                PowerupEventBus.Instance.TriggerEvent(PowerupType.PowerupTypes.JumpBoost);
            if(CompareTag("SpeedBoost"))
                PowerupEventBus.Instance.TriggerEvent(PowerupType.PowerupTypes.SpeedBoost);
            if(CompareTag("HeartBuff"))
                PowerupEventBus.Instance.TriggerEvent(PowerupType.PowerupTypes.HeartBuff);
            if(CompareTag("FireBuff"))
                PowerupEventBus.Instance.TriggerEvent(PowerupType.PowerupTypes.FireBuff);
            Destroy(gameObject);
        }
    }
}

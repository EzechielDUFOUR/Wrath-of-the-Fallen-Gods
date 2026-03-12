using UnityEngine;

public class GetBuff : MonoBehaviour
{
    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            if(CompareTag("Magnet"))
                PowerupEventBus.Instance.TriggerEvent(PowerupType.PowerupTypes.Magnet);
            if(CompareTag("SpeedPowerUp"))
                PowerupEventBus.Instance.TriggerEvent(PowerupType.PowerupTypes.SpeedPowerUp);
            if(CompareTag("HeartPowerUp"))
                PowerupEventBus.Instance.TriggerEvent(PowerupType.PowerupTypes.HeartPowerUp);
            Destroy(gameObject);
        }
    }
}

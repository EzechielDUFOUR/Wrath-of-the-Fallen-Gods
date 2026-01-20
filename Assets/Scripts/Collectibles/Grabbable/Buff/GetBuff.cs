using UnityEngine;

public class GetBuff : MonoBehaviour
{
    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            if(CompareTag("Magnet"))
                GameEvents.MagnetCollected(); // On déclenche l'event
            
            if(CompareTag("JumpBoost"))
                GameEvents.JumpBoostCollected();
                
            if(CompareTag("SpeedBoost"))
                GameEvents.SpeedBoostCollected();
            if(CompareTag("HeartBuff"))
                GameEvents.HeartBuffCollected();
            Destroy(gameObject);
        }
    }
}

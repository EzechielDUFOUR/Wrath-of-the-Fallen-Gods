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
            Destroy(gameObject);
        }
    }
}

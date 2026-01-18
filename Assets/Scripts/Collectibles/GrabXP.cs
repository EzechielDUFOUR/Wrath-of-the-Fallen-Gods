using UnityEngine;

public class GrabXP : MonoBehaviour
{
    public PlayerLevel playerLevel;

    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            PlayerLevel playerLevel = other.GetComponent<PlayerLevel>();
            if(playerLevel != null)
            {
                // Incrémente le compteur d'xp du joueur
                playerLevel.IncreaseXP(1);
            }
            Destroy(gameObject);
            
        }
    }

}

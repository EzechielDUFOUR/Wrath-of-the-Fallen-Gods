using UnityEngine;

public class GetBuff : MonoBehaviour
{
    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            // Ici tu peux appliquer le buff au joueur
            Destroy(gameObject);
        }
    }
}

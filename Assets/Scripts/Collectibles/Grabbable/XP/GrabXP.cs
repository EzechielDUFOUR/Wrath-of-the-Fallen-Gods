using UnityEngine;

public class GrabXP : MonoBehaviour
{
    public Transform player;
    public PlayerLevel playerLevel;
    private float maxAttractSpeed;
    private float attractSpeed;
    private float acceleration = 20f;
    private bool isAttracted = false;

    void Update()
    {
        if(isAttracted && player != null)
        {
            Vector3 dir = player.position - transform.position;
            maxAttractSpeed = 3f * PlayerData.Instance.moveSpeed;
            attractSpeed = Mathf.MoveTowards(attractSpeed, maxAttractSpeed, acceleration*Time.deltaTime);

            transform.position += attractSpeed * Time.deltaTime * dir.normalized;
        }    
    }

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

    // L'event OnMagnetCollected est créé dans GameEvents.cs
    // L'event OnMagnetCollected est déclenché dans GetBuff.cs (quand on le ramasse)
    // On abonne les orbes d'xp à l'event. Quand celui ci est appelé, la méthode abonnée est appelée.
    
    void OnEnable() // quand l'élément devient actif
    {
        GameEvents.OnMagnetCollected += AttractAllXPOrbs; // On abonne la méthode à l'event (lors de l'instanciation)
    }

    void OnDisable()
    {
        GameEvents.OnMagnetCollected -= AttractAllXPOrbs; // On désabonne la méthode lors du destroy
    }

    public void AttractAllXPOrbs()
    {
        if (player == null)
            player = GameObject.FindGameObjectWithTag("Player")?.transform;
        isAttracted = true;
    }
}


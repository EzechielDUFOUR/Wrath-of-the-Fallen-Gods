using UnityEngine;

public class GetXP : MonoBehaviour
{
    private PlayerSetup player;
    public PlayerLevel playerLevel;
    private Transform center;
    private float maxAttractSpeed;
    private float attractSpeed;
    private float acceleration = 20f;
    private bool isAttracted = false;

    void Update()
    {
        if(isAttracted && player != null)
        {
            Vector3 dir = center.transform.position - transform.position;
            maxAttractSpeed = 3f * PlayerData.Instance.moveSpeed * PlayerData.Instance.coefMoveSpeed;
            attractSpeed = Mathf.MoveTowards(attractSpeed, maxAttractSpeed, acceleration * Time.deltaTime);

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

    // Le script gère l'attraction des orbes d'xp lors de la prise d'un magnet + l'augmentation du 
    // niveau lors du trigger enter
    
    void OnEnable() // quand l'élément devient actif
    {
        PowerupEventBus.Instance.Subscribe(PowerupType.PowerupTypes.Magnet, AttractAllXPOrbs);
    }

    void OnDisable()
    {
        PowerupEventBus.Instance.Unsubscribe(PowerupType.PowerupTypes.Magnet, AttractAllXPOrbs);
    }

    public void AttractAllXPOrbs()
    {
        if (player == null) 
        {
            player = GameManager.Instance.player;
            center = player.centerPoint;
        }
        isAttracted = true;
    }
}


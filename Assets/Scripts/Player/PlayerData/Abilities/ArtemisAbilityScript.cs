using UnityEngine;

public class ArtemisAbilityScript : MonoBehaviour
{
    public float duration = 5f;
    private float stayTimer = 0f;
    private bool playerInside = false;
    private bool playerEverInside = false;
    private PlayerSetup player;
    public bool completed = false;

    void Start()
    {
        Collider col = GetComponent<Collider>();
        if (col == null)
        {
            var sc = gameObject.AddComponent<SphereCollider>();
            sc.isTrigger = true;
        }
        else
        {
            col.isTrigger = true;
        }

        player = GameManager.Instance.player;
    }

    void Update()
    {
        if (playerInside)
        {
            stayTimer += Time.deltaTime;
            if (stayTimer >= duration)
            {
                if (player != null)
                {
                    var lvl = player.GetComponent<PlayerLevel>();
                    if (lvl != null && PlayerData.Instance != null)
                    {
                        int xpRequired = lvl.GetXPRequired(PlayerData.Instance.playerLevel);
                        PlayerData.Instance.xpAmount = (ulong)xpRequired;
                    }
                    completed = true;
                    Destroy(gameObject);
                }
            }
        }
        else if (playerEverInside)
        {
            Destroy(gameObject);
        }
    }

    void OnTriggerEnter(Collider other)
    {
        var ps = other.GetComponentInParent<PlayerSetup>();
        if (ps != null)
        {
            playerInside = true;
            stayTimer = 0f;
            playerEverInside = true;
        }
    }

    void OnTriggerExit(Collider other)
    {
        var ps = other.GetComponentInParent<PlayerSetup>();
        if (ps != null)
            playerInside = false;
    }

    public void Initialize(float duration)
    {
        this.duration = duration;
    }
}
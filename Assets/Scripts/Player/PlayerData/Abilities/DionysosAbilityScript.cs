using System.Collections.Generic;
using UnityEngine;

public class DionysosAbilityScript : MonoBehaviour
{
    public float healPerSecond = 5f;
    public float duration = 5f;
    public float tickInterval = 0.25f;
    private float lifeTimer = 0f;
    private float tickTimer = 0f;
    private HashSet<PlayerSetup> playersInside = new HashSet<PlayerSetup>();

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
    }

    void Update()
    {
        lifeTimer += Time.deltaTime;
        if (lifeTimer >= duration * PlayerData.Instance.coefDuration)
        {
            Destroy(gameObject);
            return;
        }

        if (playersInside.Count == 0) return;

        tickTimer += Time.deltaTime;
        if (tickTimer >= tickInterval)
        {
            float effectiveTick = tickTimer; 
            tickTimer = 0f;

            float healPerTick = (healPerSecond * PlayerData.Instance.maxHealth * PlayerData.Instance.coefHealth * effectiveTick) / (duration/2);

            if (PlayerHealth.Instance != null)
            {
                foreach (var ps in playersInside)
                {
                    if (ps == null) continue;
                    PlayerHealth.Instance.Heal(healPerTick);
                }
            }
        }
    }

    void OnTriggerEnter(Collider other)
    {
        var ps = other.GetComponentInParent<PlayerSetup>();
        if (ps != null)
            playersInside.Add(ps);
    }

    void OnTriggerExit(Collider other)
    {
        var ps = other.GetComponentInParent<PlayerSetup>();
        if (ps != null)
            playersInside.Remove(ps);
    }

    public void Initialize(float baseHealPerSecond, float duration)
    {
        this.duration = duration;
        this.healPerSecond = baseHealPerSecond;
    }
}
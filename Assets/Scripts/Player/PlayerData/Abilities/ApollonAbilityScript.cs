using System.Collections.Generic;
using UnityEngine;

public class ApollonAbilityScript : MonoBehaviour
{
    [SerializeField] private List<Collider> enemies;

    [Header("Luck multiplier settings")]
    [SerializeField] private float multiplierPerEnemy = 0.1f;

    private HashSet<int> touchedEnemies = new HashSet<int>();
    private float luckOffset = 0f;
    private bool hasActiveOffset = false;

    void Start()
    {
        Collider col = GetComponent<Collider>();
        if (col != null)
        {
            col.isTrigger = true;
        }
    }

    private void OnEnable()
    {
        if (GameEvents.Instance != null)
            GameEvents.Instance.OnStateChange += HandleStateChange;
    }

    private void OnDisable()
    {
        if (GameEvents.Instance != null)
            GameEvents.Instance.OnStateChange -= HandleStateChange;
    }

    void OnTriggerEnter(Collider other)
    {
        if (other == null) return;

        var enemy = other.GetComponentInParent<EnemyHealth>();
        var boss = other.GetComponentInParent<BossHealth>();
        if (enemy != null)
        {
            touchedEnemies.Add(enemy.GetInstanceID()); // ID moins lourd à stocker
        }
        if(boss != null)
        {
            touchedEnemies.Add(boss.GetInstanceID());
        }
    }

    public void ApplyLuckMultiplier()
    {
        if (PlayerData.Instance == null) return;

        if (hasActiveOffset)
        {
            PlayerData.Instance.coefLuck -= luckOffset;
            luckOffset = 0f;
            hasActiveOffset = false;
        }

        int count = touchedEnemies.Count;
        float multiplier = 1f + count * multiplierPerEnemy;

        // offset = current_coef * (multiplier - 1)
        float offset = PlayerData.Instance.coefLuck * (multiplier - 1f);

        PlayerData.Instance.coefLuck += offset;
        luckOffset = offset;
        hasActiveOffset = true;
    }

    public void RemoveLuckOffset()
    {
        if (!hasActiveOffset || PlayerData.Instance == null) return;

        PlayerData.Instance.coefLuck -= luckOffset;
        luckOffset = 0f;
        hasActiveOffset = false;
        touchedEnemies.Clear();
    }
    private void HandleStateChange(GameEvents.GameState newState)
    {
        if (newState == GameEvents.GameState.LevelUp)
        {
            RemoveLuckOffset();
            Destroy(this.gameObject);
        }
    }
}
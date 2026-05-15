using UnityEngine;

public class DeathPulse : MonoBehaviour
{
    [SerializeField] float maxRadius = 100f;
    [SerializeField] LayerMask enemyMask;

    void Awake()
    {
        // Scan tous les colliders ennemis dans la zone
        var hits = Physics.OverlapSphere(transform.position, maxRadius, enemyMask);
        foreach (var h in hits)
        {
            var enemy = h.GetComponent<EnemyHealth>();
            var boss = h.GetComponent<BossHealth>();
            if (enemy != null && enemy.currentHealth > 0) enemy.Die();
            else if(boss != null && boss.currentHealth > 0) boss.Die(); 
        }
        Destroy(gameObject); 
    }
}
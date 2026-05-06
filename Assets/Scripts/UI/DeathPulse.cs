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
            if (enemy != null && enemy.currentHealth > 0)
                enemy.DieToDeathPulse();
        }
        Destroy(gameObject); 
    }
}
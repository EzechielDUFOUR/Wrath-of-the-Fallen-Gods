using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using System.Linq;

public class AthenaAbilityScript : MonoBehaviour
{
    [Header("Settings")]
    [SerializeField] private float attackRange = 25f, spearSpeed = 35f, liftHeight = 4f;

    private Transform target;
    private Collider targetCollider;
    private bool isActivated, isDashing;
    private Vector3 startPos;
    private Collider[] spearColliders;

    // Pool statique pour gérer toutes les instances
    public static List<AthenaAbilityScript> pool = new List<AthenaAbilityScript>();

    void OnEnable()
    {
        pool.Add(this);
        // CRUCIAL : Seule la toute première lance s'abonne à l'event global
        if (pool.Count == 1) PlayerHealth.OnPlayerDamaged += GlobalHandleImpact;
    }

    void OnDisable()
    {
        pool.Remove(this);
        // Si la lance qui gérait l'event meurt, on passe le relais à une autre ou on coupe
        PlayerHealth.OnPlayerDamaged -= GlobalHandleImpact;
        if (pool.Count > 0) PlayerHealth.OnPlayerDamaged += GlobalHandleImpact;
    }

    void Start()
    {
        spearColliders = GetComponentsInChildren<Collider>(true);
        foreach (var c in spearColliders) { c.enabled = false; c.isTrigger = true; }
    }

    private static void GlobalHandleImpact(Transform attacker)
    {
        if (attacker == null) return;

        // try to get a collider directly from the attacker (preferred)
        Collider hit = attacker.GetComponentInChildren<Collider>();
        if (hit == null) hit = attacker.GetComponent<Collider>();

        // fallback: overlap near attacker position
        if (hit == null)
        {
            hit = Physics.OverlapSphere(attacker.position, 0.5f).FirstOrDefault(c => c.CompareTag("Enemy"));
        }

        if (hit == null) return;

        // activate only the first available spear
        foreach (AthenaAbilityScript spear in pool)
        {
            if (!spear.isActivated)
            {
                spear.Activate(hit);
                break;
            }
        }
    }

    public void Activate(Collider enemy)
    {
        targetCollider = enemy;
        target = enemy.transform;
        isActivated = true;

        transform.SetParent(null); 
        startPos = transform.position;
        StartCoroutine(RotateThenDash());
    }

    void Update()
    {
        if (!isActivated || !isDashing) return;

        if (target)
        {
            Vector3 dir = (targetCollider.bounds.center - transform.position).normalized;
            transform.rotation = Quaternion.LookRotation(dir) * Quaternion.Euler(90, 0, 0);
        }

        transform.position += transform.up * spearSpeed * Time.deltaTime;

        if (Vector3.Distance(startPos, transform.position) > attackRange)
            Destroy(gameObject);
    }

    private IEnumerator RotateThenDash()
    {
        Vector3 liftTo = transform.position + Vector3.up * liftHeight;
        Quaternion startRot = transform.rotation;
        float t = 0;

        while (t < 1f)
        {
            t += Time.deltaTime / 0.2f;
            float f = Mathf.SmoothStep(0f, 1f, t);

            if (target)
            {
                Vector3 dir = (targetCollider.bounds.center - transform.position).normalized;
                Quaternion targetRot = Quaternion.LookRotation(dir) * Quaternion.Euler(90, 0, 0);
                transform.rotation = Quaternion.Slerp(startRot, targetRot, f);
            }
            transform.position = Vector3.Lerp(startPos, liftTo, f);
            yield return null;
        }

        foreach (var c in spearColliders) c.enabled = true;
        isDashing = true;
    }

    private void OnTriggerEnter(Collider other)
    {
        if (!isDashing) return;

        if (other == targetCollider || other.transform == target)
        {
            EnemyHealth eh = other.GetComponentInParent<EnemyHealth>();
            if (eh)
            {
                float damage = eh.maxHealth * Mathf.Max(PlayerData.Instance.armor * PlayerData.Instance.coefArmor, 0.1f);
                eh.TakeDamageFromPlayer(damage, false);
            }
            BossHealth bh = other.GetComponentInParent<BossHealth>();
            if(bh)
            {
                float damage = bh.maxHealth * Mathf.Min(0.05f, PlayerData.Instance.armor * PlayerData.Instance.coefArmor);
                bh.TakeDamageFromPlayer(damage, false);
            }
            Destroy(gameObject);
        }
    }
}
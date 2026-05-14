using UnityEngine;
using System.Collections.Generic;

public class ThrownShield : Projectile
{
    public float retargetRange = .3f;

    private bool reserveCleared = false;
    private EnemyHealth initialTargetHealth;
    private EnemyHealth reservedTargetHealth;
    private Transform initialTarget;
    private Vector3 startPos, dir;
    private float retargetCooldown = .1f, retargetTimer = 0f, reboundRange;
    [SerializeField] private float reboundsAmount = 2f;
    private RangeWeaponData rangeWeapon;

    // Si la target meurt, le projectile va chercher à se retarget très proche de lui.
    // S'il ne peut pas, il va tout droit jusqu'à se retarget ou dépasser l'attackRange.
    void Start()
    {
        if (sourceWeapon is Shield shield)
        {
            reboundsAmount += shield.reboundsBonus;
        }
        startPos = transform.position;
        reboundRange = PlayerData.Instance.coefAttackRange * attackRange;
        initialTarget = target;
        rangeWeapon = sourceWeapon as RangeWeaponData;
        if (rangeWeapon == null)
        {
            rangeWeapon = WeaponManager.Instance.equippedWeapon as RangeWeaponData;
        }

        if (target != null)
        {
            initialTargetHealth = target.GetComponent<EnemyHealth>();

            // La reservation initiale est déjà faite dans RangeWeaponData.Shoot
            reservedTargetHealth = initialTargetHealth;
            reserveCleared = reservedTargetHealth == null;

            dir = (GetAimPosition() - transform.position).normalized;
        }
        else
        {
            reserveCleared = true;
            dir = transform.forward;
        }
    }

    void Update()
    {
        float maxSqrDistance =
            PlayerData.Instance.coefAttackRange *
            PlayerData.Instance.coefAttackRange *
            attackRange * attackRange * 1.5f;

        if ((startPos - transform.position).sqrMagnitude > maxSqrDistance)
        {
            Destroy(gameObject);
            return;
        }

        if (target != null)
        {
            dir = (GetAimPosition() - transform.position).normalized;
        }
        else
        {
            // Retarget toutes les 0.1s
            retargetTimer += Time.deltaTime;
            if (retargetTimer >= retargetCooldown)
            {
                retargetTimer = 0f;

                if (rangeWeapon != null)
                {
                    List<Transform> newTarget = rangeWeapon.FindClosestEnemies(retargetRange, transform, 1);

                    if (newTarget.Count > 0 && newTarget[0] != null)
                    {
                        target = newTarget[0];
                        dir = (GetAimPosition() - transform.position).normalized;
                        ReserveTarget(target);
                    }
                }
            }
        }

        transform.position += dir * speed * PlayerData.Instance.coefProjectileSpeed * Time.deltaTime;
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Enemy"))
        {
            EnemyHealth enemyHealth = other.GetComponent<EnemyHealth>();
            if (enemyHealth != null)
            {
                enemyHealth.TakeDamageFromPlayer(damage, isCritical);
                ClearReservation();

                reboundsAmount -= 1f;
                if (reboundsAmount <= 0f)
                {
                    Destroy(gameObject);
                    return;
                }
                Rebound(other.transform);
            }
        }

        // Si le projectile heurte l'environnement, on le détruit
        if (other.gameObject.layer == LayerMask.NameToLayer("Environment") || other.gameObject.layer == LayerMask.NameToLayer("Interactable") || other.gameObject.layer == LayerMask.NameToLayer("Ground"))
        {
            ClearReservation();
            Destroy(gameObject);
        }
    }

    public override void ClearInitialTarget()
    {
        reserveCleared = true;
        reservedTargetHealth = null;
        initialTarget = null;
        initialTargetHealth = null;
        target = null;
    }

    void OnDestroy()
    {
        ClearReservation();
    }

    private void ClearReservation()
    {
        if (!reserveCleared && reservedTargetHealth != null)
        {
            reservedTargetHealth.UnRegisterProjectile(this, damage);
        }

        reservedTargetHealth = null;
        reserveCleared = true;
    }

    private void ReserveTarget(Transform newTarget)
    {
        if (newTarget == null) return;

        EnemyHealth enemyHealth = newTarget.GetComponent<EnemyHealth>();
        if (enemyHealth == null) return;

        if (enemyHealth == reservedTargetHealth && !reserveCleared)
        {
            return;
        }

        ClearReservation();
        enemyHealth.RegisterProjectile(this, damage);
        reservedTargetHealth = enemyHealth;
        reserveCleared = false;
    }

    void Rebound(Transform lastHit)
    {
        if (rangeWeapon == null)
        {
            target = null;
            return;
        }

        List<Transform> potentialTargets = rangeWeapon.FindClosestEnemies(reboundRange, transform, 2);

        foreach (var t in potentialTargets)
        {
            if (t == null || t == lastHit) continue;

            target = t;
            dir = (GetAimPosition() - transform.position).normalized;
            ReserveTarget(target);
            return;
        }

        target = null;
        Destroy(gameObject);
    }

    private Vector3 GetAimPosition()
    {
        if (target == null) return transform.position + transform.forward;

        Collider col = target.GetComponent<Collider>();
        return (col != null) ? col.bounds.center : target.position;
    }

    public float GetReboundsAmount() => reboundsAmount;
}
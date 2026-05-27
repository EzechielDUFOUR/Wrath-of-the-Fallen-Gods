using UnityEngine;
using System.Collections;
using System.Collections.Generic;

public class ThrownShield : Projectile
{
    public float retargetRange = .3f;

    private bool reserveCleared = false;
    private EnemyHealth initialTargetHealth;
    private BossHealth bossTargetHealth;
    private EnemyHealth reservedTargetHealth;
    private BossHealth bossReservedTargetHealth;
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
            if(target.GetComponent<EnemyHealth>() != null)
            {
                initialTargetHealth = target.GetComponent<EnemyHealth>();
                // La reservation initiale est déjà faite dans RangeWeaponData.Shoot
                reservedTargetHealth = initialTargetHealth;
                reserveCleared = reservedTargetHealth == null;
            }
            else if(target.GetComponent<BossHealth>() != null)
            {
                bossTargetHealth = target.GetComponent<BossHealth>();
                bossReservedTargetHealth = bossTargetHealth;
                reserveCleared = bossTargetHealth == null;
            }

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
            if(other.GetComponent<EnemyHealth>() != null)
            {
                EnemyHealth enemyHealth = other.GetComponent<EnemyHealth>();
                enemyHealth.TakeDamageFromPlayer(damage, isCritical);
                ClearReservation();

                // Evite que le projectile reste coincé dans le collider de l'ennemi :
                Collider projCol = GetComponent<Collider>();
                if (projCol != null)
                {
                    Physics.IgnoreCollision(other, projCol, true);
                    // Repousse légèrement le projectile vers l'extérieur du collider
                    Vector3 closest = other.ClosestPoint(transform.position);
                    Vector3 pushDir = (transform.position - closest).normalized;
                    if (pushDir.sqrMagnitude < 0.0001f)
                    {
                        pushDir = (transform.position - enemyHealth.transform.position).normalized;
                        if (pushDir.sqrMagnitude < 0.0001f) pushDir = transform.forward;
                    }
                    transform.position = closest + pushDir * 0.12f;
                    StartCoroutine(ReenableCollision(other, 0.2f));
                }

                reboundsAmount -= 1f;
                if (reboundsAmount <= 0f)
                {
                    Destroy(gameObject);
                    return;
                }
                Rebound(other.transform);
            }

            else if(other.GetComponent<BossHealth>() != null)
            {
                BossHealth bossHealth = other.GetComponent<BossHealth>();
                bossHealth.TakeDamageFromPlayer(damage, isCritical);
                ClearReservation();

                // Evite que le projectile reste coincé dans le collider du boss :
                Collider projCol = GetComponent<Collider>();
                if (projCol != null)
                {
                    Physics.IgnoreCollision(other, projCol, true);
                    Vector3 closest = other.ClosestPoint(transform.position);
                    Vector3 pushDir = (transform.position - closest).normalized;
                    if (pushDir.sqrMagnitude < 0.0001f)
                    {
                        pushDir = (transform.position - bossHealth.transform.position).normalized;
                        if (pushDir.sqrMagnitude < 0.0001f) pushDir = transform.forward;
                    }
                    transform.position = closest + pushDir * 0.12f;
                    StartCoroutine(ReenableCollision(other, 0.2f));
                }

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
        bossReservedTargetHealth = null;
        initialTarget = null;
        initialTargetHealth = null;
        bossTargetHealth = null;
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
        else if (!reserveCleared && bossReservedTargetHealth != null)
        {
            bossReservedTargetHealth.UnRegisterProjectile(this, damage);
        }

        reservedTargetHealth = null;
        bossReservedTargetHealth = null;
        reserveCleared = true;
    }

    private IEnumerator ReenableCollision(Collider otherCollider, float delay)
    {
        yield return new WaitForSeconds(delay);
        Collider projCol = GetComponent<Collider>();
        if (otherCollider != null && projCol != null)
        {
            Physics.IgnoreCollision(otherCollider, projCol, false);
        }
    }

    private void ReserveTarget(Transform newTarget)
    {
        if (newTarget == null) return;

        if(newTarget.GetComponent<EnemyHealth>() != null)
        {
            EnemyHealth enemyHealth = newTarget.GetComponent<EnemyHealth>();
            if (enemyHealth == reservedTargetHealth && !reserveCleared)
            {
                return;
            }
            ClearReservation();
            enemyHealth.RegisterProjectile(this, damage);
            reservedTargetHealth = enemyHealth;
            reserveCleared = false;
        }

        else if(newTarget.GetComponent<BossHealth>()!= null)
        {
            BossHealth bossHealth = newTarget.GetComponent<BossHealth>();
            if(bossHealth == bossReservedTargetHealth && !reserveCleared) return;
            ClearReservation();
            bossHealth.RegisterProjectile(this, damage);
            bossReservedTargetHealth = bossHealth;
            reserveCleared = false;
        }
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
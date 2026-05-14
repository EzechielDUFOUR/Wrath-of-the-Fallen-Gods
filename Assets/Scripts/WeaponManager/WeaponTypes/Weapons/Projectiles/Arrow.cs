using UnityEngine;
using System.Collections.Generic;

public class Arrow : Projectile
{
    public float retargetRange = .3f;

    [SerializeField] private float spinSpeed = 360f;
    [SerializeField] private int piercedEnemiesAmount = 0;

    private bool reserveCleared = false;
    private EnemyHealth initialTargetHealth;
    private Transform initialTarget;
    private Vector3 startPos, dir;
    private float retargetCooldown = .1f, retargetTimer = 0f;
    private int remainingHits;
    private readonly HashSet<EnemyHealth> hitEnemies = new HashSet<EnemyHealth>();


    // Si la target meurt, le projectile va chercher à se retarget très proche de lui. S'il ne peut pas il va tout droit 
    // jusqu'à soit se retarget, soit dépasser l'attackrange et se destroy.
    void Start()
    {
        if (sourceWeapon is Bow bow)
        {
            piercedEnemiesAmount += bow.piercedBonus;
        }
        startPos = transform.position;
        initialTarget = target;
        if(target != null)
        {
            initialTargetHealth = target.GetComponent<EnemyHealth>();
            dir = (target.position - transform.position).normalized;
        }
        else
        {
            dir = transform.forward;
        }
    }

    void Update()
    {
        transform.rotation = Quaternion.LookRotation(dir) * Quaternion.Euler(0, 0, spinSpeed * Time.time);
        if((startPos - transform.position).sqrMagnitude > PlayerData.Instance.coefAttackRange * PlayerData.Instance.coefAttackRange * attackRange*attackRange)
        {
            Destroy(gameObject);
        }

        if(target != null)
        {
            dir = (GetAimPosition() - transform.position).normalized;
        }

        else
        {
            // On retarget toutes les .1f
            retargetTimer += Time.deltaTime;
            if(retargetTimer >= retargetCooldown)
            {
                retargetTimer = 0f;
                
                // On vérifie que l'arme actuelle est une arme à distance (RangeWeaponData)
                // Si c'est le cas, on la met dans la variable "rangeWeapon"
                RangeWeaponData rangeWeapon = sourceWeapon as RangeWeaponData;
                if (rangeWeapon == null)
                {
                    rangeWeapon = WeaponManager.Instance.equippedWeapon as RangeWeaponData;
                }

                if (rangeWeapon != null)
                {
                    List<Transform> newTarget = rangeWeapon.FindClosestEnemies(retargetRange, transform, 1);
                    if (newTarget.Count != 0)
                    {
                        target = newTarget[0];
                        if (target != null) dir = (target.position - transform.position).normalized;
                    }
                }
            }
        }
        transform.position += dir * speed * PlayerData.Instance.coefProjectileSpeed * Time.deltaTime;
    }

    private Vector3 GetAimPosition()
    {
        if (target == null) return transform.position + transform.forward;

        Collider col = target.GetComponent<Collider>();
        return (col != null) ? col.bounds.center : target.position;
    }

    private void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag("Enemy")) { /* environnement -> destroy */ return; }

        EnemyHealth enemyHealth = other.GetComponent<EnemyHealth>();
        if (enemyHealth == null || hitEnemies.Contains(enemyHealth)) return;

        hitEnemies.Add(enemyHealth);
        enemyHealth.TakeDamageFromPlayer(damage, isCritical);

        if (!reserveCleared && initialTargetHealth != null)
        {
            initialTargetHealth.UnRegisterProjectile(this, damage);
            reserveCleared = true;
        }

        remainingHits--;
        if (remainingHits <= 0)
            Destroy(gameObject);
        else
            Physics.IgnoreCollision(other, GetComponent<Collider>()); // évite multi‑hit même ennemi
    }

    public override void ClearInitialTarget()
    {
        reserveCleared = true;
        initialTarget = null;
        initialTargetHealth = null;
        target = null;
    }

    void OnDestroy()
    {
        // Si la target est détruite, on retire les dégâts réservés.
        if(initialTarget != null && !reserveCleared)
        {
            initialTargetHealth.UnRegisterProjectile(this, damage);
        }
    }
    public float GetPiercedEnemies() => piercedEnemiesAmount;

}
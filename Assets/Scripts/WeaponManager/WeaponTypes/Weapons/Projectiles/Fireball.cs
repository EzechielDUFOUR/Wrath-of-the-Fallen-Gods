using UnityEngine;
using System.Collections.Generic;
using UnityEngine.VFX;

public class Fireball : Projectile
{
    public float retargetRange = .3f;

    private bool reserveCleared = false;
    private EnemyHealth initialTargetHealth;
    private BossHealth bossTargetHealth;
    private Transform initialTarget;
    private Vector3 startPos, dir;
    private Collider[] hits = new Collider[64];
    private float retargetCooldown = .1f, retargetTimer = 0f;
    [SerializeField] private LayerMask enemyMask;
    [SerializeField] private float explosionRange = 2f;
    [SerializeField] private VisualEffect explosionVFX;

    // Si la target meurt, le projectile va chercher à se retarget très proche de lui. S'il ne peut pas il va tout droit 
    // jusqu'à soit se retarget, soit dépasser l'attackrange et se destroy.
    void Start()
    {
        if (sourceWeapon is FireStaff staff)
        {
            explosionRange += staff.explosionRangeBonus;
        }
        startPos = transform.position;
        initialTarget = target;
        if(target != null)
        {
            initialTargetHealth = target.GetComponent<EnemyHealth>();
            bossTargetHealth = target.GetComponent<BossHealth>();
            dir = (GetAimPosition() - transform.position).normalized;
        }
        else
        {
            dir = transform.forward;
        }

        transform.rotation = Quaternion.LookRotation(dir, Vector3.up);
    }

    void Update()
    {
        if((startPos - transform.position).sqrMagnitude > PlayerData.Instance.coefAttackRange * PlayerData.Instance.coefAttackRange * attackRange*attackRange)
        {
            Destroy(gameObject);
            return;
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
                if (WeaponManager.Instance.equippedWeapon is RangeWeaponData rangeWeapon)
                {
                    // On utilise "rangeWeapon" pour accéder à la méthode !
                    List<Transform> newTarget = rangeWeapon.FindClosestEnemies(retargetRange, transform, 1);
                    
                    if(newTarget.Count != 0)
                    {
                        target = newTarget[0];
                        if (target != null) dir = (GetAimPosition() - transform.position).normalized;
                    }
                }
            }
        }
        transform.rotation = Quaternion.LookRotation(dir, Vector3.up);
        transform.position += dir * speed * PlayerData.Instance.coefProjectileSpeed * Time.deltaTime;
    }

    private void OnTriggerEnter(Collider other)  // Fonctionne avec un collider ayant l'option isTrigger activée. Utiliser OnCollisionEnter n'aurait pas nécessité isTrigger mais bien d'avoir un rigidBody, ce qu'on va éviter par souci d'optimisation
    {
        if (other.CompareTag("Enemy") || other.gameObject.layer == LayerMask.NameToLayer("Environment") || other.gameObject.layer == LayerMask.NameToLayer("Interactable") || other.gameObject.layer == LayerMask.NameToLayer("Ground"))
        {
            int count = Physics.OverlapSphereNonAlloc(transform.position, explosionRange, hits, enemyMask);
            SpawnExplosionVfx(other);
            for(int i = 0; i < count; i++)
            {
                if(hits[i] == null) continue;
                if(hits[i].GetComponent<EnemyHealth>() != null) 
                {
                    EnemyHealth enemyHealth = hits[i].GetComponent<EnemyHealth>();
                    enemyHealth.TakeDamageFromPlayer(damage, isCritical);
                }
                else if(hits[i].GetComponent<BossHealth>() != null)
                {
                    BossHealth bossHealth = hits[i].GetComponent<BossHealth>();
                    bossHealth.TakeDamageFromPlayer(damage, isCritical);
                }
            }

            if (!reserveCleared && initialTargetHealth != null)
            {
                initialTargetHealth.UnRegisterProjectile(this, damage);
                reserveCleared = true;
            }
            else if (!reserveCleared && bossTargetHealth != null)
            {
                bossTargetHealth.UnRegisterProjectile(this, damage);
                reserveCleared = true;
            }
            Destroy(gameObject);
        }
        
        // Si le boulet heurte l'environnement on détruit le boulet
        // if (other.gameObject.layer == LayerMask.NameToLayer("Environment") || other.gameObject.layer == LayerMask.NameToLayer("Interactable") || other.gameObject.layer == LayerMask.NameToLayer("Ground"))
        // {
        //     if(!reserveCleared && initialTargetHealth != null)
        //     {
        //         if(initialTargetHealth != null) initialTargetHealth.UnRegisterProjectile(this, damage);
        //         else if(bossTargetHealth != null) bossTargetHealth.UnRegisterProjectile(this, damage);
        //         reserveCleared = true;
        //     }
        //     Destroy(gameObject);
        // }
    }

    private Vector3 GetAimPosition()
    {
        if (target == null) return transform.position + transform.forward;

        Collider col = target.GetComponent<Collider>();
        return (col != null) ? col.bounds.center : target.position;
    }

    public override void ClearInitialTarget()
    {
        reserveCleared = true;
        initialTarget = null;
        initialTargetHealth = null;
        bossTargetHealth = null;
        target = null;
    }

    void OnDestroy()
    {
        // Si la target est détruite, on retire les dégâts réservés.
        if(initialTarget != null && !reserveCleared)
        {
            if(initialTargetHealth != null) initialTargetHealth.UnRegisterProjectile(this, damage);
            else if(bossTargetHealth != null) bossTargetHealth.UnRegisterProjectile(this, damage);
        }
    }

    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, explosionRange);
    }
    public float GetExplosionRange() => explosionRange;

    private void SpawnExplosionVfx(Collider other)
    {
        Vector3 hitPoint = other.ClosestPoint(transform.position);
        var vfx = Instantiate(explosionVFX, hitPoint, Quaternion.identity, sourceWeapon.projectileParent);
        vfx.SetFloat("Range", explosionRange);
        Destroy(vfx.gameObject, .25f); 
    }
}

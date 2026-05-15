using UnityEngine;
using System.Collections.Generic;

public class Arrow : Projectile
{
    [SerializeField] private float spinSpeed = 360f;
    [SerializeField] private int piercedEnemiesAmount = 0;

    private bool reserveCleared = false;
    private EnemyHealth initialTargetHealth;
    private BossHealth bossTargetHealth;
    private Transform initialTarget;
    private Vector3 startPos, dir;
    private int remainingHits;
    private readonly HashSet<EnemyHealth> hitEnemies = new HashSet<EnemyHealth>();
    private readonly HashSet<BossHealth> hitBoss = new HashSet<BossHealth>();
    


    // Si la target meurt, le projectile va chercher à se retarget très proche de lui. S'il ne peut pas il va tout droit 
    // jusqu'à soit se retarget, soit dépasser l'attackrange et se destroy.
    void Start()
    {
        if (sourceWeapon is Bow bow)
        {
            piercedEnemiesAmount += bow.piercedBonus;
        }
        remainingHits = Mathf.Max(1, piercedEnemiesAmount + 1);
        startPos = transform.position;
        initialTarget = target;
        if(target != null)
        {
            if(target.GetComponent<EnemyHealth>() != null) initialTargetHealth = target.GetComponent<EnemyHealth>();
            else if(target.GetComponent<BossHealth>() != null) bossTargetHealth = target.GetComponent<BossHealth>();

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
        transform.position += dir * speed * PlayerData.Instance.coefProjectileSpeed * Time.deltaTime;
    }

    private Vector3 GetAimPosition()
    {
        if (target == null) return transform.position + transform.forward;

        var playerCenter = GameManager.Instance.player.centerPoint;
        Collider col = target.GetComponent<Collider>();
        if(col.bounds.center.y <= playerCenter.position.y) return col.bounds.center;
        else return new Vector3(col.bounds.center.x, playerCenter.position.y, col.bounds.center.z);
    }

    private void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag("Enemy")) { /* environnement -> destroy */ return; }

        EnemyHealth enemyHealth = other.GetComponent<EnemyHealth>();
        BossHealth bossHealth = other.GetComponent<BossHealth>();
        if(enemyHealth != null && !(hitEnemies.Contains(enemyHealth)))
        {
            hitEnemies.Add(enemyHealth);
            enemyHealth.TakeDamageFromPlayer(damage, isCritical); 
            target = null;
        }
        else if(bossHealth != null && !(hitBoss.Contains(bossHealth)))
        {
            hitBoss.Add(bossHealth);
            bossHealth.TakeDamageFromPlayer(damage, isCritical);
            target = null;
        }
        else return;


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
    public float GetPiercedEnemies() => piercedEnemiesAmount;

}
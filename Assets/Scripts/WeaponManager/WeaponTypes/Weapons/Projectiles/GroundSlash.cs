using UnityEngine;
using System.Collections;

public class GroundSlash : Projectile
{
    [SerializeField] private Vector3 visualRotationOffsetEuler = Vector3.zero;
    [Header("Effets Visuels")]
    [SerializeField] private ParticleSystem mainSlashParticles; // Glissez ici le component de la trainée/slash
    [SerializeField] private float slowingPercentage;
    
    private Vector3 startPos, dir;
    private bool isStopping = false; // Pour stopper le mouvement

    void Start()
    {
        if (sourceWeapon is Club club)
        {
            slowingPercentage += club.slowingBonus;
        }
        
        startPos = transform.position;

        if (target != null)
        {
            dir = target.position - transform.position;
        }
        else
        {
            dir = transform.forward;
        }

        dir.y = 0f;
        if (dir.sqrMagnitude < 0.0001f)
        {
            dir = Vector3.forward;
        }

        dir.Normalize();
        transform.rotation = Quaternion.LookRotation(dir, Vector3.up) * Quaternion.Euler(visualRotationOffsetEuler);
    }

    void Update()
    {
        // Si on est en train de s'arrêter, on ne calcule plus le mouvement
        if (isStopping) return;

        // Calcul de la distance max
        float maxRange = PlayerData.Instance.coefAttackRange * attackRange;
        if ((startPos - transform.position).sqrMagnitude > maxRange * maxRange)
        {
            StopProjectile();
            return;
        }

        transform.position += dir * speed * PlayerData.Instance.coefProjectileSpeed * Time.deltaTime;
    }

    private void OnTriggerEnter(Collider other)
    {
        if (isStopping) return; // Évite de frapper plusieurs fois pendant l'arrêt

        if (other.CompareTag("Enemy"))
        {
            if (other.GetComponent<EnemyHealth>())
            {
                EnemyHealth enemyHealth = other.GetComponent<EnemyHealth>();
                enemyHealth.TakeDamageFromPlayer(damage, isCritical);
                if(other.GetComponent<EnemyBehaviour>() != null)
                {
                    EnemyBehaviour movement = other.GetComponent<EnemyBehaviour>();
                    movement.StartSlowing(slowingPercentage);
                }
            }
            if (other.GetComponent<BossHealth>())
            {
                BossHealth bossHealth = other.GetComponent<BossHealth>();
                bossHealth.TakeDamageFromPlayer(damage, isCritical);
                if(other.GetComponent<BossBehaviour>() != null)
                {
                    BossBehaviour movement = other.GetComponent<BossBehaviour>();
                    movement.StartSlowing(slowingPercentage);
                }
            }
        }

        if (other.gameObject.layer == LayerMask.NameToLayer("Environment") || other.gameObject.layer == LayerMask.NameToLayer("Interactable"))
        {
            Destroy(gameObject);
        }
    }

    private void StopProjectile()
    {
        if (isStopping) return;
        
        isStopping = true;

        // Arrête l'émission de particules spécifiques
        if (mainSlashParticles != null)
        {
            var emission = mainSlashParticles.emission;
            emission.enabled = false; 
            // Note: On coupe l'émission pour laisser les particules déjà nées finir leur vie naturellement
        }

        StartCoroutine(Destruction());
    }

    IEnumerator Destruction()
    {
        yield return new WaitForSeconds(1.5f);
        Destroy(gameObject);
    }

    public float GetSlowingPercentage() => slowingPercentage;
}
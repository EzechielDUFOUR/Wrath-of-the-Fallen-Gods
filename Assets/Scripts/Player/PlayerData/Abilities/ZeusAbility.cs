using System.Collections;
using UnityEngine;
using UnityEngine.VFX;

[CreateAssetMenu(fileName = "ZeusAbility", menuName = "Scriptable Objects/Abilities/ZeusAbility")]
public class ZeusAbility : DivinityAbility
{
    [SerializeField] private float damageMultiplier;
    [SerializeField] private GameObject lightningPrefab;
    [SerializeField] private float range;
    private Transform parent;
    public override IEnumerator UseAbility(MonoBehaviour runner)
    {
        PlayerSetup player = GameManager.Instance.player;

        float radius = PlayerData.Instance.coefAttackRange * range;
        Collider[] results = new Collider[128];

        // Utilise le point central du joueur si disponible
        Vector3 origin = player != null && player.centerPoint != null ? player.centerPoint.position : Vector3.zero;

        // Récupère la LayerMask depuis PlayerShoot si le composant existe
        PlayerShoot shooter = player != null ? player.GetComponent<PlayerShoot>() : null;
        int hitCount = 0;
        
        if (shooter != null)
        {
            hitCount = Physics.OverlapSphereNonAlloc(origin, radius, results, shooter.enemyLayer);
        }
        else
        {
            hitCount = Physics.OverlapSphereNonAlloc(origin, radius, results);
        }

        for (int i = 0; i < hitCount; i++)
        {
            Collider c = results[i];
            if (c == null) continue;

            EnemyHealth enemy = c.GetComponentInParent<EnemyHealth>();
            BossHealth boss = c.GetComponentInParent<BossHealth>();

            Transform target = enemy != null ? enemy.transform : boss.transform;
            Vector3 spawnPos = target != null ? target.position : c.transform.position;

            // Instancie un VFX lightning sur la position de l'ennemi
            if (lightningPrefab != null)
            {
                if (parent == null)
                {
                    var container = new GameObject("Abilities");
                    parent = container.transform;
                }
                GameObject vfxObj = Object.Instantiate(lightningPrefab, spawnPos, Quaternion.identity, parent);
                var vfx = vfxObj != null ? vfxObj.GetComponent<VisualEffect>() : null;
                if (vfx != null) vfx.Play();
                Object.Destroy(vfxObj, 1.2f);
            }

            float dealtDamage = damageMultiplier * PlayerData.Instance.coefDamage;
            if(enemy != null) enemy.TakeDamageFromPlayer(dealtDamage, false);
            if(boss != null) boss.TakeDamageFromPlayer(dealtDamage, false);
        }

        yield return new WaitForSeconds(duration);
    }
}
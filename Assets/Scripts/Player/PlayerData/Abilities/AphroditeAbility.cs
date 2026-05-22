using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.VFX;

[CreateAssetMenu(fileName = "AphroditeAbility", menuName = "Scriptable Objects/Abilities/AphroditeAbility")]
public class AphroditeAbility : DivinityAbility
{
    [SerializeField] private GameObject heartStunVfxPrefab;
    [SerializeField] private GameObject heartVfxPrefab;
    [SerializeField] private float range = 25f;

    public override IEnumerator UseAbility(MonoBehaviour runner)
    {
        PlayerSetup player = GameManager.Instance.player;
        float effectiveDuration = duration * PlayerData.Instance.coefDuration;

        GameObject playerHearts = null;

        // Spawn du prefab au pied du joueur (GroundCheck si présent)
        if (heartVfxPrefab != null && player != null)
        {
            Transform footAnchor = player.transform.Find("GroundCheck");
            if (footAnchor == null) footAnchor = player.centerPoint != null ? player.centerPoint : player.transform;
            Vector3 worldPos = footAnchor.position;

            // 1. On instancie le GameObject
            playerHearts = Instantiate(heartVfxPrefab, player.playerModel.transform);

            playerHearts.transform.localPosition = player.transform.InverseTransformPoint(worldPos);
            playerHearts.transform.localRotation = Quaternion.identity;

            // 2. On récupère le composant VisualEffect pour modifier la propriété
            VisualEffect vfx = playerHearts.GetComponent<VisualEffect>();
            if (vfx != null)
            {
                vfx.SetFloat("Duration", effectiveDuration);
            }
            else
            {
                Debug.LogError("Le prefab n'a pas de composant VisualEffect !");
            }

            Destroy(playerHearts, effectiveDuration);
        }

        float radius = PlayerData.Instance.coefAttackRange * range;
        Collider[] results = new Collider[128];

        Vector3 origin = player != null && player.centerPoint != null ? player.centerPoint.position : Vector3.zero;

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

        List<Component> affected = new List<Component>();

        for (int i = 0; i < hitCount; i++)
        {
            Collider c = results[i];
            if (c == null) continue;

            EnemyHealth enemy = c.GetComponentInParent<EnemyHealth>();
            BossHealth boss = c.GetComponentInParent<BossHealth>();

            if (enemy != null && enemy.currentHealth > 0)
            {
                AphroditeCharmEffect charmEffect = enemy.GetComponent<AphroditeCharmEffect>();
                if (charmEffect == null) charmEffect = enemy.gameObject.AddComponent<AphroditeCharmEffect>();

                charmEffect.Initialize(effectiveDuration, heartStunVfxPrefab);
                affected.Add(enemy);
                continue;
            }

            if (boss != null && boss.currentHealth > 0)
            {
                AphroditeCharmEffect charmEffect = boss.GetComponent<AphroditeCharmEffect>();
                if (charmEffect == null) charmEffect = boss.gameObject.AddComponent<AphroditeCharmEffect>();

                charmEffect.Initialize(effectiveDuration, heartStunVfxPrefab);
                affected.Add(boss);
                continue;
            }
        }

        if (affected.Count == 0)
        {
            if (playerHearts != null) Destroy(playerHearts);
            yield break;
        }

        float elapsed = 0f;
        while (elapsed < effectiveDuration)
        {
            bool anyAlive = false;
            for (int i = 0; i < affected.Count; i++)
            {
                var h = affected[i];
                if (h == null) continue;

                EnemyHealth eh = h as EnemyHealth;
                if (eh != null && eh.currentHealth > 0)
                {
                    anyAlive = true;
                    break;
                }

                BossHealth bh = h as BossHealth;
                if (bh != null && bh.currentHealth > 0)
                {
                    anyAlive = true;
                    break;
                }
            }

            if (!anyAlive) break;

            elapsed += Time.deltaTime;
            yield return null;
        }

        if (playerHearts != null && elapsed < effectiveDuration)
        {
            Destroy(playerHearts);
        }
    }
}

public class AphroditeCharmEffect : MonoBehaviour
{
    private float duration;
    private GameObject heartStunVfxPrefab;
    private GameObject heartsInstance;

    public void Initialize(float duration, GameObject vfxPrefab)
    {
        this.duration = duration;
        this.heartStunVfxPrefab = vfxPrefab;
        StartCoroutine(CharmRoutine());
    }

    private IEnumerator CharmRoutine()
    {
        EnemyHealth enemyHealth = GetComponent<EnemyHealth>();
        BossHealth bossHealth = GetComponent<BossHealth>();
        EnemyBehaviour movement = GetComponent<EnemyBehaviour>();
        BossBehaviour bossMovement = GetComponent<BossBehaviour>();
        EnemyAttack attack = GetComponentInChildren<EnemyAttack>(); // Attaché à la hitbox
        Rigidbody rb = GetComponent<Rigidbody>();
        Animator animator = GetComponentInChildren<Animator>();

        // 1. STUN ET PACIFICATION
        if (animator != null) animator.SetBool("isStunned", true);
        if (movement != null) movement.SetStun(true);
        if (bossMovement != null) bossMovement.SetStun(true);
        if (attack != null) attack.enabled = false;

        // Stopper le momentum
        // if (rb != null)
        // {
        //     rb.linearVelocity = Vector3.zero;
        //     rb.angularVelocity = Vector3.zero;
        // }

        if (heartStunVfxPrefab != null && heartsInstance == null)
        {
            Transform anchor = transform.Find("Anchor");

            if (anchor != null)
            {
                heartsInstance = Instantiate(heartStunVfxPrefab, anchor, false);
            }
            else
            {
                Vector3 spawnPos = transform.position + (Vector3.up * 2f);
                heartsInstance = Instantiate(heartStunVfxPrefab, spawnPos, Quaternion.identity, transform);
            }
        }

        yield return new WaitForSeconds(duration);

        if (animator != null) animator.SetBool("isStunned", false);
        if (movement != null) movement.SetStun(false);
        if (bossMovement != null) bossMovement.SetStun(false);
        if (enemyHealth != null && enemyHealth.currentHealth > 0)
        {
            if (attack != null) attack.enabled = true;
        }
        if (bossHealth != null && bossHealth.currentHealth > 0)
        {
            // Boss attacks are driven by BossBehaviour; un-stunning the boss is sufficient.
        }

        if (heartsInstance != null) Destroy(heartsInstance);
        Destroy(this);
    }
}
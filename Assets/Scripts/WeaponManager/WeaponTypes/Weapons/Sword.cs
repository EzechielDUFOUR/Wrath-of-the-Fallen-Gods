using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using UnityEngine.VFX;

[CreateAssetMenu(fileName = "Sword", menuName = "Scriptable Objects/Sword")]
public class Sword : MeleeWeaponData
{
    [Header("Sword Hitbox")]
    [SerializeField] private Vector3 hitboxOffset;
    [SerializeField] private Vector3 hitboxSize;

    [Header("Slash VFX")]
    [SerializeField] private GameObject slashVfxPrefab;
    private Transform projectileParent;

    protected override int CollectHitsNonAlloc(Transform origin, Collider[] results, Vector3 direction)
    {
        float finalScale = 1f + (PlayerData.Instance.coefAttackRange - 1f) * 0.5f;
        Quaternion attackRotation = Quaternion.LookRotation(direction.normalized);

        Vector3 hitboxRange = new Vector3(hitboxSize.x * finalScale, hitboxSize.y, hitboxSize.z * finalScale);

        Vector3 localCenter = hitboxOffset;
        float baseHalfZ = hitboxSize.z * 0.5f;
        float extraPush = (hitboxSize.z * (finalScale - 1f)) * 0.5f;
        
        localCenter.z += (baseHalfZ * finalScale); 
        Vector3 center = origin.position + (attackRotation * localCenter);

        CreateDebugCube(center, attackRotation, hitboxRange);

        return Physics.OverlapBoxNonAlloc(center, hitboxRange * 0.5f, results, attackRotation, enemyLayer);
    }

    public override void Attack()
    {
        if (GameManager.Instance == null || GameManager.Instance.player == null) return;

        PlayerSetup player = GameManager.Instance.player;
        // Transform origin = ResolveAttackOrigin(player);
        // if (origin == null) return;

        EnsureBuffer();

        uniqueHits.Clear();

        float finalScale = 1f + (PlayerData.Instance.coefAttackRange - 1f) * 0.5f;

        Vector3 hitboxRange = new Vector3(
            hitboxSize.x * finalScale, 
            hitboxSize.y, 
            hitboxSize.z * finalScale
        );

        List<Transform> enemies = FindClosestEnemies(hitboxRange.z, player.transform, 1);

        if (enemies.Count == 0)
            return;

        Vector3 direction = enemies[0].position - player.transform.position;
        direction.y = 0;

        int repeats = (int)(PlayerData.Instance.amount * PlayerData.Instance.coefAmount);
        player.StartCoroutine(PerformRepeatedHits(player.transform, direction, repeats));
    }

    private IEnumerator PerformRepeatedHits(Transform origin, Vector3 direction, int repeats)
    {
        int processed = 0;
        float mult_damage = (repeats / 5 > 1) ? repeats / 5 : 1;
        for (int rep = 0; rep < Mathf.Min(repeats, 5); rep++)
        {
            int hitCount = CollectHitsNonAlloc(origin, hitBuffer, direction);

            float finalDamage = attackDamage * PlayerData.Instance.coefDamage * mult_damage;

            for (int i = 0; i < hitCount; i++)
            {
                Collider c = hitBuffer[i];
                if (c == null) continue;

                EnemyHealth enemy = c.GetComponentInParent<EnemyHealth>();
                if (enemy == null) continue;
                if (!uniqueHits.Add(enemy)) continue;
                if (onlyTargetableEnemies && !enemy.IsTargetable()) continue;

                enemy.TakeDamage(finalDamage);
                processed++;
            }

            // SpawnSlashVfx(origin, direction);

            float interval = 1f / (attackSpeed * PlayerData.Instance.coefAttackSpeed);
            interval /= Mathf.Max(1, PlayerData.Instance.amount * PlayerData.Instance.coefAmount);
            yield return new WaitForSeconds(interval);
        }
    }

    private void CreateDebugCube(Vector3 position, Quaternion rotation, Vector3 hitbox)
    {
        GameObject cube = GameObject.CreatePrimitive(PrimitiveType.Cube);
        
        // On enlève TOUTE physique pour éviter les doubles collisions ou bugs
        Destroy(cube.GetComponent<Collider>());

        cube.transform.position = position;
        cube.transform.rotation = rotation;
        cube.transform.localScale = hitbox;

        // Changement de couleur pour bien le voir (Rouge transparent)
        Renderer ren = cube.GetComponent<Renderer>();
        ren.material = new Material(Shader.Find("Sprites/Default")); // Shader simple sans calcul de lumière
        ren.material.color = new Color(1, 0, 0, 0.3f);

        Destroy(cube, 0.2f); // Durée courte pour suivre l'attaque
    }
}
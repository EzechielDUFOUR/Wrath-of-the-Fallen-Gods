using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using UnityEngine.VFX; 
using UnityEngine.SceneManagement;

[CreateAssetMenu(fileName = "Aura", menuName = "Scriptable Objects/Weapons/Aura")]
public class Aura : MeleeWeaponData
{
    [SerializeField] private float auraRadius;
    public float AuraRadius => auraRadius;
    [SerializeField] private GameObject auraVfxPrefab;
    
    // CHANGEMENT ICI : On utilise le type VisualEffect au lieu de GameObject
    private VisualEffect spawnedVfx; 

    protected override int CollectHitsNonAlloc(Transform origin, Collider[] results, Vector3 direction)
    {
        float radius = auraRadius * PlayerData.Instance.coefAttackRange * 0.5f;
        return Physics.OverlapSphereNonAlloc(origin.position, radius, results, enemyLayer);
    }

    public void InitAura(Transform parent)
    {
        if (auraVfxPrefab != null && spawnedVfx == null)
        {
            GameObject vfxObj = Instantiate(auraVfxPrefab, parent);
            spawnedVfx = vfxObj.GetComponent<VisualEffect>();
            vfxObj.transform.localScale = Vector3.one;
            vfxObj.transform.localPosition = Vector3.zero;

            UpdateVfxRadius();
        }
    }

    public void ClearSpawnedVfxReference()
    {
        spawnedVfx = null;
    }

    private void UpdateVfxRadius()
    {
        if (spawnedVfx != null)
        {
            string sceneName = SceneManager.GetActiveScene().name;
            string lower = sceneName != null ? sceneName.ToLowerInvariant() : string.Empty;
            if (lower.Contains("menu") || lower.Contains("selection"))
            {
                spawnedVfx.SetFloat("AuraRadius", 0f);
                return;
            }

            float coef = 1f;
            if (PlayerData.Instance != null) coef = PlayerData.Instance.coefAttackRange;
            float currentRadius = auraRadius * coef;
            spawnedVfx.SetFloat("AuraRadius", currentRadius);
        }
    }

    public override bool Attack()
    {
        if (GameManager.Instance == null || GameManager.Instance.player == null) return false;

        PlayerSetup player = GameManager.Instance.player;

        EnsureBuffer();
        uniqueHits.Clear();

        int hitCount = CollectHitsNonAlloc(player.transform, hitBuffer, Vector3.zero);

        if (hitCount == 0)
        {
            return false;
        }

        float baseDamage = attackDamage * PlayerData.Instance.coefDamage;
        float critChance = PlayerData.Instance.critRate * PlayerData.Instance.coefCritRate * 100f;
        float critMultiplier = PlayerData.Instance.critDamage * PlayerData.Instance.coefCritDamage;
        int repeats = (int)(PlayerData.Instance.amount * PlayerData.Instance.coefAmount);

        for (int rep = 0; rep < repeats; rep++)
        {
            for (int i = 0; i < hitCount; i++)
            {
                Collider c = hitBuffer[i];
                if (c == null) continue;

                EnemyHealth enemy = c.GetComponentInParent<EnemyHealth>();
                if (enemy == null) continue;
                if (!uniqueHits.Add(enemy)) continue;
                if (onlyTargetableEnemies && !enemy.IsTargetable()) continue;

                bool isCritical = Random.Range(0f, 100f) <= critChance;
                float dealtDamage = isCritical ? baseDamage * critMultiplier : baseDamage;

                enemy.TakeDamageFromPlayer(dealtDamage, isCritical);
            }
        }

        UpdateVfxRadius();
        return true;
    }
}
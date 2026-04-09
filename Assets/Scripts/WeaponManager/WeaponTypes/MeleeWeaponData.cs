using UnityEngine;
using System.Collections.Generic;

public abstract class MeleeWeaponData : WeaponData
{
    [Header("Melee Common")]
    [SerializeField, Min(1)] private int hitBufferSize = 32;
    [SerializeField] private bool onlyTargetableEnemies = true;

    // [Header("Slash VFX (optional)")]
    // [SerializeField] private GameObject slashVfxPrefab;
    // [SerializeField] private Vector3 slashVfxLocalOffset = Vector3.zero;
    // [SerializeField] private bool attachVfxToWeaponSlot = true;

    private Collider[] hitBuffer;
    private readonly HashSet<EnemyHealth> uniqueHits = new HashSet<EnemyHealth>(); 

    // Chaque arme define sa propre hitbox ici (box, sphere, cone, etc.)
    protected abstract int CollectHitsNonAlloc(Transform origin, Collider[] results);

    public override void Attack()
    {
        if (GameManager.Instance == null || GameManager.Instance.player == null) return;

        PlayerSetup player = GameManager.Instance.player;
        // Transform origin = ResolveAttackOrigin(player);
        // if (origin == null) return;

        EnsureBuffer();

        uniqueHits.Clear();
        int hitCount = CollectHitsNonAlloc(player.transform, hitBuffer);

        float finalDamage = attackDamage * PlayerData.Instance.coefDamage;

        for (int i = 0; i < hitCount; i++)
        {
            Collider c = hitBuffer[i];
            if (c == null) continue;

            EnemyHealth enemy = c.GetComponentInParent<EnemyHealth>();
            if (enemy == null) continue;
            if (!uniqueHits.Add(enemy)) continue; // evite double hit si plusieurs colliders
            if (onlyTargetableEnemies && !enemy.IsTargetable()) continue;

            enemy.TakeDamage(finalDamage);
        }

        // SpawnSlashVfx(player, player.transform);
    }

    protected virtual Transform ResolveAttackOrigin(PlayerSetup player)
    {
        WeaponPoser poser = player.GetComponentInChildren<WeaponPoser>();
        if (poser != null && poser.weaponSlot != null) return poser.weaponSlot;
        if (player.centerPoint != null) return player.centerPoint;
        return player.transform;
    }

    private void EnsureBuffer()
    {
        int size = Mathf.Max(1, hitBufferSize);
        if (hitBuffer == null || hitBuffer.Length != size)
            hitBuffer = new Collider[size];
    }

    // private void SpawnSlashVfx(PlayerSetup player, Transform origin)
    // {
    //     if (slashVfxPrefab == null) return;

    //     Transform parent = null;
    //     if (attachVfxToWeaponSlot)
    //     {
    //         WeaponPoser poser = player.GetComponentInChildren<WeaponPoser>();
    //         if (poser != null) parent = poser.weaponSlot;
    //     }

    //     Vector3 pos = origin.TransformPoint(slashVfxLocalOffset);
    //     Object.Instantiate(slashVfxPrefab, pos, origin.rotation, parent);
    // }

}
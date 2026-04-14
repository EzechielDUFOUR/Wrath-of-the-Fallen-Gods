using UnityEngine;
using System.Collections.Generic;

public abstract class MeleeWeaponData : WeaponData
{
    [Header("Melee Common")]
    [SerializeField, Min(1)] private int hitBufferSize = 32;
    [SerializeField] protected bool onlyTargetableEnemies = true;

    // [Header("Slash VFX (optional)")]
    // [SerializeField] private GameObject slashVfxPrefab;
    // [SerializeField] private Vector3 slashVfxLocalOffset = Vector3.zero;
    // [SerializeField] private bool attachVfxToWeaponSlot = true;

    protected Collider[] hitBuffer;
    protected readonly HashSet<EnemyHealth> uniqueHits = new HashSet<EnemyHealth>(); 

    // Chaque arme define sa propre hitbox ici (box, sphere, cone, etc.)
    protected abstract int CollectHitsNonAlloc(Transform origin, Collider[] results, Vector3 direction);

    protected virtual Transform ResolveAttackOrigin(PlayerSetup player)
    {
        WeaponPoser poser = player.GetComponentInChildren<WeaponPoser>();
        if (poser != null && poser.weaponSlot != null) return poser.weaponSlot;
        if (player.centerPoint != null) return player.centerPoint;
        return player.transform;
    }

    protected void EnsureBuffer()
    {
        int size = Mathf.Max(1, hitBufferSize);
        if (hitBuffer == null || hitBuffer.Length != size)
            hitBuffer = new Collider[size];
    }
}
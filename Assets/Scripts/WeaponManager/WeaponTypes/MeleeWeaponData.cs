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

    protected virtual Transform ResolveAttackOrigin(PlayerSetup player, WeaponPoser.Hand hand)
    {
        WeaponPoser poser = player.GetComponentInChildren<WeaponPoser>();
        if (poser == null) return player.centerPoint != null ? player.centerPoint : player.transform;

        Transform slot = (hand == WeaponPoser.Hand.Right) ? poser.rightWeaponSlot : poser.leftWeaponSlot;
        if (slot != null) return slot;

        return player.centerPoint != null ? player.centerPoint : player.transform;
    }

    protected void EnsureBuffer()
    {
        int size = Mathf.Max(1, hitBufferSize);
        if (hitBuffer == null || hitBuffer.Length != size)
            hitBuffer = new Collider[size];
    }
}
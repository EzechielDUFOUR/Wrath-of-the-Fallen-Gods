using UnityEngine;
using UnityEngine.Animations.Rigging;

public class WeaponPoser : MonoBehaviour
{
    [Header("Rig References")]
    public Rig fingerRig;
    public TwoBoneIKConstraint handConstraint;
    public MultiParentConstraint[] fingerConstraints;

    [Header("Settings")]
    public Transform weaponSlot;

    private GameObject currentWeapon;
    private RigBuilder rigBuilder;

    private void Awake()
    {
        rigBuilder = GetComponent<RigBuilder>();
    }

    public void EquipWeapon(GameObject weaponPrefab)
    {
        if (weaponPrefab == null)
        {
            Debug.LogWarning("WeaponPoser: weaponPrefab is null.");
            return;
        }

        if (weaponSlot == null)
        {
            Debug.LogError("WeaponPoser: weaponSlot is not assigned.");
            return;
        }

        if (currentWeapon != null)
        {
            ClearAuraPreviewReference(currentWeapon);
            Destroy(currentWeapon);
        }

        Transform gripPrefab = FindDeepChildByName(weaponPrefab.transform, "ref_right_hand_grip");
        bool isHeldWeapon = (gripPrefab != null);

        if (isHeldWeapon)
        {
            currentWeapon = Instantiate(weaponPrefab, weaponSlot);

            BindHandTarget();
            BindFingerTargets();

            rigBuilder.Build();

            if (handConstraint != null) handConstraint.weight = 1f;
            if (fingerRig != null) fingerRig.weight = 1f;
        }
        else
        {
            // If it doesn't have a grip, it's a weapon like Aura. Connect it to the character root.
            currentWeapon = Instantiate(weaponPrefab, transform);
            currentWeapon.transform.localPosition = Vector3.zero;
            currentWeapon.transform.localRotation = Quaternion.identity;

            TryInitAuraPreview(currentWeapon);

            rigBuilder.Build();

            if (handConstraint != null) handConstraint.weight = 0f;
            if (fingerRig != null) fingerRig.weight = 0f;
        }
    }

    private void TryInitAuraPreview(GameObject weaponInstance)
    {
        if (weaponInstance == null) return;

        WeaponDataContainer container = weaponInstance.GetComponent<WeaponDataContainer>();
        if (container == null) return;
        if (container.weaponData is not Aura auraData) return;

        auraData.InitAura(weaponInstance.transform);
    }

    private void ClearAuraPreviewReference(GameObject weaponInstance)
    {
        if (weaponInstance == null) return;

        WeaponDataContainer container = weaponInstance.GetComponent<WeaponDataContainer>();
        if (container == null) return;
        if (container.weaponData is not Aura auraData) return;

        auraData.ClearSpawnedVfxReference();
    }

    private Transform FindDeepChildByName(Transform root, string wantedName)
    {
        if (root == null) return null;

        Transform[] all = root.GetComponentsInChildren<Transform>(true);
        foreach (Transform t in all)
        {
            if (t.name == wantedName)
                return t;
        }

        return null;
    }

    private void BindHandTarget()
    {
        if (handConstraint == null || currentWeapon == null) return;

        Transform grip = FindDeepChildByName(currentWeapon.transform, "ref_right_hand_grip");
        if (grip == null)
        {
            Debug.LogWarning("WeaponPoser: ref_right_hand_grip not found on weapon prefab.");
            return;
        }

        var data = handConstraint.data;
        data.target = grip;
        handConstraint.data = data;
    }

    private void BindFingerTargets()
    {
        if (currentWeapon == null || fingerConstraints == null || fingerConstraints.Length == 0) return;

        Transform poserRoot = FindDeepChildByName(currentWeapon.transform, "Hand_Poser_R");
        if (poserRoot == null)
        {
            Debug.LogWarning("WeaponPoser: Hand_Poser_R not found on weapon prefab.");
            return;
        }

        foreach (var constraint in fingerConstraints)
        {
            if (constraint == null) continue;

            string baseName = constraint.gameObject.name;
            if (baseName.StartsWith("Constraint_"))
                baseName = baseName.Substring("Constraint_".Length);

            string targetName = baseName + "_Target";
            Transform target = FindDeepChildByName(poserRoot, targetName);
            if (target == null)
            {
                Debug.LogWarning("WeaponPoser: missing finger target " + targetName);
                continue;
            }

            var data = constraint.data;
            var sources = data.sourceObjects;

            // Assignation dynamique complete
            sources.Clear();
            sources.Add(new WeightedTransform(target, 1f));

            data.sourceObjects = sources;
            constraint.data = data;
            constraint.weight = 1f;
        }
    }
}
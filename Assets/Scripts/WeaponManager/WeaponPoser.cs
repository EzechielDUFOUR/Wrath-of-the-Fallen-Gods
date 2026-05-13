using UnityEngine;
using UnityEngine.Animations.Rigging;

public class WeaponPoser : MonoBehaviour
{
    public enum Hand
    {
        Right,
        Left
    }

    public static WeaponPoser Instance {get; private set;}

    [Header("Rig References - Right")]
    public Rig fingerRig;
    public TwoBoneIKConstraint handConstraint;
    public MultiParentConstraint[] fingerConstraints;

    [Header("Rig References - Left")]
    public Rig leftFingerRig;
    public TwoBoneIKConstraint leftHandConstraint;
    public MultiParentConstraint[] leftFingerConstraints;

    [Header("Weapon Slots")]
    public Transform rightWeaponSlot;
    public Transform leftWeaponSlot;
    public Transform projectileParent;

    private const string RightGripName = "ref_right_hand_grip";
    private const string LeftGripName = "ref_left_hand_grip";
    private const string RightPoserName = "Hand_Poser_R";
    private const string LeftPoserName = "Hand_Poser_L";

    private GameObject currentRightWeapon;
    private GameObject currentLeftWeapon;
    private RigBuilder rigBuilder;
    private bool rightRigActive;
    private bool leftRigActive;

    private void Awake()
    {
        if(Instance != null && Instance)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
        
        rigBuilder = GetComponent<RigBuilder>();
        if (rigBuilder == null)
        {
            Debug.LogError("WeaponPoser: RigBuilder is missing on the same GameObject.");
        }
    }

    // Backward compatibility: defaults to right hand.
    public void EquipWeapon(GameObject weaponPrefab)
    {
        EquipWeapon(weaponPrefab, Hand.Right);
    }

    public void EquipWeapon(GameObject weaponPrefab, Hand hand)
    {
        if (weaponPrefab == null)
        {
            Debug.LogWarning("WeaponPoser: weaponPrefab is null.");
            return;
        }

        Transform slot = (hand == Hand.Right) ? rightWeaponSlot : leftWeaponSlot;
        if (slot == null)
        {
            Debug.LogError("WeaponPoser: weapon slot is not assigned for " + hand + ".");
            return;
        }

        GameObject currentWeapon = (hand == Hand.Right) ? currentRightWeapon : currentLeftWeapon;
        if (currentWeapon != null)
        {
            ClearAuraPreviewReference(currentWeapon);
            Destroy(currentWeapon);
        }

        string gripName = (hand == Hand.Right) ? RightGripName : LeftGripName;
        string poserName = (hand == Hand.Right) ? RightPoserName : LeftPoserName;
        string sideLabel = (hand == Hand.Right) ? "right" : "left";
        TwoBoneIKConstraint handIk = (hand == Hand.Right) ? handConstraint : leftHandConstraint;
        MultiParentConstraint[] fingerIk = (hand == Hand.Right) ? fingerConstraints : leftFingerConstraints;

        bool hasGrip = FindDeepChildByName(weaponPrefab.transform, gripName) != null;

        if (hasGrip)
        {
            GameObject weaponInstance = Instantiate(weaponPrefab, slot);
            var container = weaponInstance.GetComponent<WeaponDataContainer>();
            if (container != null && container.weaponData != null)
            {
                container.weaponData.projectileParent = projectileParent;
            }
            bool handOk = BindHandTarget(handIk, weaponInstance, gripName, sideLabel);
            bool fingersOk = BindFingerTargets(fingerIk, weaponInstance, poserName, sideLabel);

            if (rigBuilder != null) rigBuilder.Build();

            SetConstraintWeight(handIk, handOk);
            SetRigActive(hand, handOk || fingersOk);

            SetCurrentWeapon(hand, weaponInstance);
        }
        else
        {
            GameObject weaponInstance = Instantiate(weaponPrefab, transform);
            weaponInstance.transform.localPosition = Vector3.zero;
            weaponInstance.transform.localRotation = Quaternion.identity;

            TryInitAuraPreview(weaponInstance);

            if (rigBuilder != null) rigBuilder.Build();

            DisableRigging(hand);

            SetCurrentWeapon(hand, weaponInstance);
        }
    }

    public void UnequipWeapon(Hand hand)
    {
        GameObject currentWeapon = (hand == Hand.Right) ? currentRightWeapon : currentLeftWeapon;
        if (currentWeapon != null)
        {
            ClearAuraPreviewReference(currentWeapon);
            Destroy(currentWeapon);
            SetCurrentWeapon(hand, null);
        }

        DisableRigging(hand);

        if (rigBuilder != null) rigBuilder.Build();
    }

    public void UnequipAll()
    {
        UnequipWeapon(Hand.Right);
        UnequipWeapon(Hand.Left);
    }

    private void SetCurrentWeapon(Hand hand, GameObject weapon)
    {
        if (hand == Hand.Right)
            currentRightWeapon = weapon;
        else
            currentLeftWeapon = weapon;
    }

    private void DisableRigging(Hand hand)
    {
        if (hand == Hand.Right)
        {
            ClearHandTarget(handConstraint);
            ClearFingerConstraints(fingerConstraints);
            SetConstraintWeight(handConstraint, false);
            rightRigActive = false;
        }
        else
        {
            ClearHandTarget(leftHandConstraint);
            ClearFingerConstraints(leftFingerConstraints);
            SetConstraintWeight(leftHandConstraint, false);
            leftRigActive = false;
        }

        SetRigWeights(rightRigActive, leftRigActive);
    }

    private void SetRigActive(Hand hand, bool active)
    {
        if (hand == Hand.Right)
            rightRigActive = active;
        else
            leftRigActive = active;

        SetRigWeights(rightRigActive, leftRigActive);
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

    private bool BindHandTarget(TwoBoneIKConstraint constraint, GameObject weaponInstance, string gripName, string sideLabel)
    {
        if (constraint == null || weaponInstance == null) return false;

        Transform grip = FindDeepChildByName(weaponInstance.transform, gripName);

        var data = constraint.data;
        data.target = grip;
        constraint.data = data;

        if (grip == null)
        {
            Debug.LogWarning("WeaponPoser: " + gripName + " not found on weapon prefab (" + sideLabel + ").");
            return false;
        }

        return true;
    }

    private void ClearHandTarget(TwoBoneIKConstraint constraint)
    {
        if (constraint == null) return;

        var data = constraint.data;
        data.target = null;
        constraint.data = data;
    }

    private bool BindFingerTargets(MultiParentConstraint[] constraints, GameObject weaponInstance, string poserName, string sideLabel)
    {
        if (weaponInstance == null || constraints == null || constraints.Length == 0) return false;

        Transform poserRoot = FindDeepChildByName(weaponInstance.transform, poserName);
        if (poserRoot == null)
        {
            Debug.LogWarning("WeaponPoser: " + poserName + " not found on weapon prefab (" + sideLabel + ").");
            ClearFingerConstraints(constraints);
            return false;
        }

        bool anyBound = false;

        foreach (var constraint in constraints)
        {
            if (constraint == null) continue;

            string baseName = constraint.gameObject.name;
            if (baseName.StartsWith("Constraint_"))
                baseName = baseName.Substring("Constraint_".Length);

            string targetName = baseName + "_Target";
            Transform target = FindDeepChildByName(poserRoot, targetName);
            if (target == null)
            {
                Debug.LogWarning("WeaponPoser: missing finger target " + targetName + " (" + sideLabel + ").");
                ClearConstraintSources(constraint);
                constraint.weight = 0f;
                continue;
            }

            var data = constraint.data;
            var sources = data.sourceObjects;

            sources.Clear();
            sources.Add(new WeightedTransform(target, 1f));

            data.sourceObjects = sources;
            constraint.data = data;
            constraint.weight = 1f;
            anyBound = true;
        }

        return anyBound;
    }

    private void ClearFingerConstraints(MultiParentConstraint[] constraints)
    {
        if (constraints == null) return;

        foreach (var constraint in constraints)
        {
            if (constraint == null) continue;
            ClearConstraintSources(constraint);
            constraint.weight = 0f;
        }
    }

    private void ClearConstraintSources(MultiParentConstraint constraint)
    {
        if (constraint == null) return;

        var data = constraint.data;
        var sources = data.sourceObjects;
        sources.Clear();
        data.sourceObjects = sources;
        constraint.data = data;
    }

    private void SetConstraintWeight(TwoBoneIKConstraint constraint, bool enabled)
    {
        if (constraint != null)
            constraint.weight = enabled ? 1f : 0f;
    }

    private void SetRigWeights(bool rightActive, bool leftActive)
    {
        bool useSharedForLeft = leftFingerRig == null || leftFingerRig == fingerRig;

        if (fingerRig != null)
            fingerRig.weight = (rightActive || (useSharedForLeft && leftActive)) ? 1f : 0f;

        if (!useSharedForLeft && leftFingerRig != null)
            leftFingerRig.weight = leftActive ? 1f : 0f;
    }
}
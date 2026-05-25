using UnityEngine;
using System;
using System.Collections.Generic;
using UnityEngine.UI;
using TMPro;

public class ChangeSelectedWeapon : MonoBehaviour
{
    [SerializeField] private List<GameObject> WeaponPrefabs_R;
    [SerializeField] private List<GameObject> WeaponPrefabs_L;
    [SerializeField] private GameData data;
    [SerializeField] private WeaponPoser weaponPoser;
    [Header("UI Information")]
    [SerializeField] private TMP_Text infoText;

    private int currentIndex = 0;

    void Awake()
    {
        if(WeaponPrefabs_R == null || WeaponPrefabs_R.Count == 0 || WeaponPrefabs_L == null || WeaponPrefabs_L.Count == 0) return;
    }

    void Start()
    {
        weaponPoser.EquipWeapon(WeaponPrefabs_R[0], WeaponPoser.Hand.Right);
    }

    public void SwitchWeapons(int sens)
    {
        if (WeaponPrefabs_R == null || WeaponPrefabs_R.Count == 0 || WeaponPrefabs_L == null || WeaponPrefabs_L.Count == 0 || sens == 0 || weaponPoser == null) return;
        int count = WeaponPrefabs_R.Count;
        int nextIndex = WrapIndex(currentIndex + sens, count);

        currentIndex = nextIndex;
        weaponPoser.EquipWeapon(WeaponPrefabs_R[currentIndex], WeaponPoser.Hand.Right);
        UpdateInfoText(WeaponPrefabs_R[currentIndex]);
    }

    int WrapIndex(int i, int count)
    {
        if(count == 0) return 0;
        i %= count;
        if (i < 0) i += count;
        return i;
    }

    public void ConfirmSelection()
    {
        data.selectedWeapon = WeaponPrefabs_R[currentIndex].transform;
        // data.selectedWeapon_L = WeaponPrefabs_L[currentIndex].transform;
    }

    private void UpdateInfoText(GameObject weaponPrefab)
    {
        if (infoText == null || weaponPrefab == null) return;
        var container = weaponPrefab.GetComponent<WeaponDataContainer>();
        if (container == null || container.weaponData == null)
        {
            infoText.text = string.Empty;
            return;
        }

        var w = container.weaponData;

        string displayName = w.weaponName;
        if (string.IsNullOrWhiteSpace(displayName))
            displayName = weaponPrefab.name;

        // Clean common editor suffixes and side markers
        displayName = displayName.Replace("(Clone)", "").Trim();
        if (displayName.EndsWith("_r", StringComparison.OrdinalIgnoreCase) || displayName.EndsWith("_l", StringComparison.OrdinalIgnoreCase))
            displayName = displayName.Substring(0, displayName.Length - 2).TrimEnd();
        displayName = displayName.Replace('_', ' ');

        string formattedText = $"<size=120%>{displayName}</size>\n\n";
        formattedText += $"<size=90%><i>Difficulty : {w.weaponDifficulty}</i></size>\n\n";

        string desc = w.weaponDescription ?? string.Empty;
        if (!string.IsNullOrEmpty(desc))
        {
            desc = desc.Replace("{attackDamage}", w.attackDamage.ToString());
            desc = desc.Replace("{attackSpeed}", w.attackSpeed.ToString());
            desc = desc.Replace("{attackRange}", w.attackRange.ToString());
            if (w is RangeWeaponData rangeW)
            {
                desc = desc.Replace("{projectileSpeed}", rangeW.projectileSpeed.ToString());
            }
            // Weapon-specific placeholders
            if (w is Sword sword)
            {
                desc = desc.Replace("{bleedingBonus}", sword.bleedingBonus.ToString());
            }
            if (w is Shield shield)
            {
                desc = desc.Replace("{reboundsBonus}", shield.reboundsBonus.ToString());
            }
            if (w is Club club)
            {
                desc = desc.Replace("{slowingBonus}", club.slowingBonus.ToString());
            }
            if (w is Bow bow)
            {
                desc = desc.Replace("{piercedBonus}", bow.piercedBonus.ToString());
            }
            if (w is FireStaff fireStaff)
            {
                desc = desc.Replace("{explosionRangeBonus}", fireStaff.explosionRangeBonus.ToString());
            }
            if (w is Aura aura)
            {
                desc = desc.Replace("{auraRadius}", aura.AuraRadius.ToString());
            }
        }

        formattedText += $"<size=80%>{desc}</size>";
        infoText.text = formattedText;
    }

    public void UpdateCurrentInfo()
    {
        if (WeaponPrefabs_R == null || WeaponPrefabs_R.Count == 0) return;
        UpdateInfoText(WeaponPrefabs_R[currentIndex]);
    }

}
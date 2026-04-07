using UnityEngine;
using System.Collections.Generic;
using UnityEngine.UI;

public class ChangeSelectedWeapon : MonoBehaviour
{
    [SerializeField] private List<GameObject> WeaponPrefabs;
    [SerializeField] private GameData data;
    [SerializeField] private WeaponPoser weaponPoser;

    private int currentIndex = 0;

    void Awake()
    {
        if(WeaponPrefabs == null || WeaponPrefabs.Count == 0) return;
    }

    void Start()
    {
        weaponPoser.EquipWeapon(WeaponPrefabs[0]);
    }

    public void SwitchWeapons(int sens)
    {
        if (WeaponPrefabs == null || WeaponPrefabs.Count == 0 || sens == 0 || weaponPoser == null) return;
        int count = WeaponPrefabs.Count;
        int nextIndex = WrapIndex(currentIndex + sens, count);

        currentIndex = nextIndex;
        weaponPoser.EquipWeapon(WeaponPrefabs[currentIndex]);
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
        data.selectedWeapon = WeaponPrefabs[currentIndex].transform;
    }

}
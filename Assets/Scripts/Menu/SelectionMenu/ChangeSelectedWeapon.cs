using UnityEngine;
using System.Collections.Generic;
using UnityEngine.UI;

public class ChangeSelectedWeapon : MonoBehaviour
{
    [SerializeField] private List<GameObject> WeaponPrefabs_R;
    [SerializeField] private List<GameObject> WeaponPrefabs_L;
    [SerializeField] private GameData data;
    [SerializeField] private WeaponPoser weaponPoser;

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

}
using UnityEngine;
using System.Collections;

public class HephaistosAbilityScript : MonoBehaviour
{
    public void Initialize(float duration, Transform selectedPrefab)
    {
        StopAllCoroutines();
        WeaponPoser.Instance.UnequipWeapon(WeaponPoser.Hand.Left);

        if (selectedPrefab == null) return;
        StartCoroutine(AbilityCoroutine(duration, selectedPrefab));
    }
    private IEnumerator AbilityCoroutine(float duration, Transform selectedPrefab)
    {
        WeaponPoser.Instance.EquipWeapon(selectedPrefab.gameObject, WeaponPoser.Hand.Left);
        
        yield return new WaitForSeconds(duration);

        WeaponPoser.Instance.UnequipWeapon(WeaponPoser.Hand.Left);
        WeaponManager.Instance.temporaryEquippedWeapon = null;
        Destroy(gameObject);
    }
}

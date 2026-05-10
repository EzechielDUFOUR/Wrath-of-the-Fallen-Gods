using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "HephaistosAbility", menuName = "Scriptable Objects/Abilities/HephaistosAbility")]
public class HephaistosAbility : DivinityAbility
{
    [SerializeField] private GameObject hephaistosAbility;
    [SerializeField] private List<Transform> WeaponPrefabs;
    private List<Transform> WeaponPrefabs_;
    [SerializeField] private Transform abilityParent;
    [SerializeField] private float duration = 7f;
    private List<WeaponData> WeaponData_;

    public override IEnumerator UseAbility(MonoBehaviour runner)
    {
        // Toujours travailler sur une copie temporaire
        List<Transform> weaponPrefabsCopy = new List<Transform>(WeaponPrefabs);

        // On retire l'arme déjà équipée
        Transform toRemove = null;
        foreach (var w in weaponPrefabsCopy)
        {
            if (w.GetComponent<WeaponDataContainer>().weaponData == WeaponManager.Instance.equippedWeapon)
            {
                toRemove = w;
                break;
            }
        }
        if (toRemove != null)
            weaponPrefabsCopy.Remove(toRemove);

        if (weaponPrefabsCopy.Count == 0) yield break; // Sécurité

        int pick = Random.Range(0, weaponPrefabsCopy.Count);
        var selected = weaponPrefabsCopy[pick];

        WeaponManager.Instance.temporaryEquippedWeapon = selected.GetComponent<WeaponDataContainer>().weaponData;
        if(WeaponManager.Instance.temporaryEquippedWeapon is Aura auraData)
        {
            PlayerSetup player = GameManager.Instance.player;
            auraData.InitAura(player.transform);
        }
        var go = Instantiate(hephaistosAbility, Vector3.zero, Quaternion.identity, abilityParent).GetComponent<HephaistosAbilityScript>();
        
        go.Initialize(duration, selected);

        yield return new WaitForSeconds(duration);
    }
}
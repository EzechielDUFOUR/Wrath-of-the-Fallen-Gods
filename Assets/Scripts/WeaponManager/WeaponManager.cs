using System.Collections;
using UnityEngine;

public class WeaponManager : MonoBehaviour
{
    public static WeaponManager Instance { get; private set; }

    [Header("Equipped Weapon")]
    public WeaponData equippedWeapon;
    public GameData data;

    private Transform selectedWeaponPrefab;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        ResolveSelectedWeaponData();
    }

    private IEnumerator Start()
    {
        yield return new WaitUntil(() => GameManager.Instance != null && GameManager.Instance.player != null);
        EquipSelectedWeaponVisual();
    }

    private void ResolveSelectedWeaponData()
    {
        if (data == null)
        {
            Debug.LogError("WeaponManager: GameData reference is missing.");
            return;
        }

        selectedWeaponPrefab = data.selectedWeapon;
        if (selectedWeaponPrefab == null)
        {
            Debug.LogWarning("WeaponManager: no selected weapon prefab in GameData.");
            return;
        }

        WeaponDataContainer container = selectedWeaponPrefab.GetComponent<WeaponDataContainer>();
        if (container == null || container.weaponData == null)
        {
            Debug.LogError("WeaponManager: selected prefab has no WeaponDataContainer / weaponData.");
            return;
        }

        equippedWeapon = container.weaponData;
    }

    private void EquipSelectedWeaponVisual()
    {
        if (selectedWeaponPrefab == null)
        {
            ResolveSelectedWeaponData();
            if (selectedWeaponPrefab == null) return;
        }

        PlayerSetup player = GameManager.Instance.player;
        if (player == null)
        {
            Debug.LogWarning("WeaponManager: player is not registered yet.");
            return;
        }

        WeaponPoser poser = player.GetComponentInChildren<WeaponPoser>();
        if (poser == null)
        {
            Debug.LogError("WeaponManager: WeaponPoser not found on player hierarchy.");
            return;
        }

        poser.EquipWeapon(selectedWeaponPrefab.gameObject, WeaponPoser.Hand.Left);
        poser.EquipWeapon(selectedWeaponPrefab.gameObject, WeaponPoser.Hand.Right);
    }

    public void AddWeapon(WeaponData weapon)
    {
        equippedWeapon = weapon;
    }
}
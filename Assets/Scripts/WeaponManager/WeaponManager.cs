using System.Collections;
using UnityEngine;

public class WeaponManager : MonoBehaviour
{
    public static WeaponManager Instance { get; private set; }

    [Header("Equipped Weapon")]
    public WeaponData equippedWeapon;
    public WeaponData temporaryEquippedWeapon;
    public GameData data;

    private Transform selectedWeaponPrefab_R;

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

        selectedWeaponPrefab_R = data.selectedWeapon;
        if (selectedWeaponPrefab_R == null)
        {
            Debug.LogWarning("WeaponManager: no selected weapon prefab in GameData.");
            return;
        }

        WeaponDataContainer container = selectedWeaponPrefab_R.GetComponent<WeaponDataContainer>();
        if (container == null || container.weaponData == null)
        {
            Debug.LogError("WeaponManager: selected prefab has no WeaponDataContainer / weaponData.");
            return;
        }

        equippedWeapon = Instantiate(container.weaponData);
    }

    private void EquipSelectedWeaponVisual()
    {
        if (selectedWeaponPrefab_R == null)
        {
            ResolveSelectedWeaponData();
            if (selectedWeaponPrefab_R == null) return;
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

        // poser.EquipWeapon(selectedWeaponPrefab_L.gameObject, WeaponPoser.Hand.Left); -> pour la capacité d'hephaistos
        poser.EquipWeapon(selectedWeaponPrefab_R.gameObject, WeaponPoser.Hand.Right);
    }

    public void AddWeapon(WeaponData weapon)
    {
        equippedWeapon = weapon;
    }
}
using UnityEngine;
using TMPro;
using UnityEngine.UI;

public class XPText : MonoBehaviour
{

    [SerializeField] private PrefabPlacer prefabPlacer;

    private PlayerData playerData;
    private PlayerLevel playerLevel;
    private TextMeshProUGUI text;

    void OnEnable()
    {
        prefabPlacer.OnPlayerSpawned += PlayerSetup;
    }

    void OnDisable()
    {
        prefabPlacer.OnPlayerSpawned -= PlayerSetup;
    }

    private void PlayerSetup()
    {
        var player = GameManager.Instance.player;
        if (player == null) return;
        playerData = player.GetComponent<PlayerData>();
        playerLevel = player.GetComponent<PlayerLevel>();
        text = GetComponent<TextMeshProUGUI>();
    }

    void Update()
    {
        if(playerData == null) return;
        text.text = "Level " + playerData.playerLevel;
    }
}

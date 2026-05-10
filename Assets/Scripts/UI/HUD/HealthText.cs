using UnityEngine;
using TMPro;
using UnityEngine.UI;

public class HealthText : MonoBehaviour
{
    
    [SerializeField] private PrefabPlacer prefabPlacer;
    private PlayerData playerData;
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
        text = GetComponent<TextMeshProUGUI>();
    }

    void Update()
    {
        if(PlayerHealth.Instance == null ) return;
        text.text = PlayerHealth.Instance.currentHealth + " / " + PlayerHealth.Instance.maxHealth;
    }
}

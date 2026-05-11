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
        string currentHealth = (PlayerHealth.Instance.currentHealth >= 1 || PlayerHealth.Instance.currentHealth == 0) ? Mathf.RoundToInt(PlayerHealth.Instance.currentHealth).ToString() : PlayerHealth.Instance.currentHealth.ToString("F1");
        string maxHealth = PlayerHealth.Instance.maxHealth < 1 ? PlayerHealth.Instance.maxHealth.ToString("F1") : Mathf.RoundToInt(PlayerHealth.Instance.maxHealth).ToString();
        text.text = currentHealth + " / " + maxHealth;
    }
}

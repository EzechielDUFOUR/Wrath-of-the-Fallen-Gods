using UnityEngine;
using TMPro;

public class PlayerLevelUI : MonoBehaviour
{
    private TextMeshProUGUI playerLevelText;
    private PlayerData playerData;
    void Start()
    {
        PlayerSetup player = GameManager.Instance.player;
        playerLevelText = GetComponent<TextMeshProUGUI>();
        playerData = player.GetComponent<PlayerData>();
    }

    void Update()
    {
        playerLevelText.text = $"Level : {playerData.playerLevel}"; 
    }
}

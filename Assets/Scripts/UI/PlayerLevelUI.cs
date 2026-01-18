using UnityEngine;
using TMPro;
using NUnit.Framework.Constraints;

public class PlayerLevelUI : MonoBehaviour
{
    public Transform player;
    private TextMeshProUGUI playerLevelText;
    private PlayerData playerData;
        void Start()
    {
        playerLevelText = GetComponent<TextMeshProUGUI>();
        playerData = player.GetComponent<PlayerData>();
    }

    void Update()
    {
        playerLevelText.text = $"Level : {playerData.playerLevel}"; 
    }
}

using UnityEngine;
using UnityEngine.UI;


public class XPBar : MonoBehaviour
{
    private PlayerData playerData;
    private PlayerLevel playerLevel;
    public Slider slider;
    void Start()
    {
        PlayerSetup player = GameManager.Instance.player;
        if(player != null)
        {
            playerData = player.GetComponent<PlayerData>();
            playerLevel = player.GetComponent<PlayerLevel>();
        }

    }
    void Update()
    {
        if(playerData != null && playerLevel != null)
        {
            slider.maxValue = playerLevel.GetXPRequired(playerData.playerLevel);
            slider.value = playerData.xpAmount;
        }
    }
}
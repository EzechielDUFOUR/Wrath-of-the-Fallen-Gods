using UnityEngine;
using UnityEngine.UI;


public class XpBar : MonoBehaviour
{
public Transform player;
private PlayerData playerData;
private PlayerLevel playerLevel;
public Slider slider;
    void Start()
    {
        playerData = player.GetComponent<PlayerData>();
        playerLevel = player.GetComponent<PlayerLevel>();
    }
    void Update()
    {
        slider.maxValue = playerLevel.GetXPRequired(playerData.playerLevel);
        slider.value = playerData.xpAmount;
    }
}
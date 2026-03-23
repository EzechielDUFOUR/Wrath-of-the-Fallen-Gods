// using UnityEngine;
// using UnityEngine.UI;


// public class XPBar : MonoBehaviour
// {
//     private PlayerData playerData;
//     private PlayerLevel playerLevel;
//     public Slider slider;
//     void Start()
//     {
//         PlayerSetup player = GameManager.Instance.player;
//         if(player != null)
//         {
//             playerData = player.GetComponent<PlayerData>();
//             playerLevel = player.GetComponent<PlayerLevel>();
//         }

//     }
//     void Update()
//     {
//         if(playerData != null && playerLevel != null)
//         {
//             slider.maxValue = playerLevel.GetXPRequired(playerData.playerLevel);
//             slider.value = playerData.xpAmount;
//         }
//     }
// }

using TMPro;
using UnityEngine;
using UnityEngine.UI;
using DG.Tweening;

public class XPBar : MonoBehaviour
{
    [SerializeField] private Image xpBarFillImage;
    private float lastRatio = 1f;

    private PlayerData playerData;
    private PlayerLevel playerLevel;

    void Start()
    {
        PlayerSetup player = GameManager.Instance.player;
        if(player != null)
        {
            playerData = player.GetComponent<PlayerData>();
            playerLevel = player.GetComponent<PlayerLevel>();
        }
        if (xpBarFillImage != null) xpBarFillImage.fillAmount = 1f;
        lastRatio = 1f;
    }

    void Update()
    {
        if (playerData == null && playerLevel == null) return;
        if (xpBarFillImage == null) return;

        int requiredXp = playerLevel.GetXPRequired(playerData.playerLevel);
        float ratio = (float)playerData.xpAmount / (float)requiredXp;
        if (Mathf.Approximately(ratio, lastRatio)) return;
        lastRatio = ratio;

        // Kill previous tweens to avoid stacking / safeMode warnings
        if (xpBarFillImage != null) xpBarFillImage.DOKill();

        // Fill main bar immediately
        if (xpBarFillImage != null)
            xpBarFillImage.DOFillAmount(ratio, 0.25f).SetEase(Ease.InOutSine).SetUpdate(true);
    }
}
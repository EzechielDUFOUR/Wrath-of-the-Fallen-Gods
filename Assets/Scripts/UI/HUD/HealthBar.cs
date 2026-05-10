using TMPro;
using UnityEngine;
using UnityEngine.UI;
using DG.Tweening;

public class HealthBar : MonoBehaviour
{
    [SerializeField] private Image healthBarFillImage;
    [SerializeField] private Image healthBarTrailingFillImage;
    [SerializeField] private float trailDelay = 0.4f;
    private float lastRatio = 1f;

    void Start()
    {
        GameEvents.Instance.ChangeState(GameEvents.GameState.Gameplay);
        if (healthBarFillImage != null) healthBarFillImage.fillAmount = 1f;
        if (healthBarTrailingFillImage != null) healthBarTrailingFillImage.fillAmount = 1f;

        lastRatio = 1f;
    }

    void Update()
    {
        if (PlayerHealth.Instance == null) return;
        if (healthBarFillImage == null && healthBarTrailingFillImage == null) return;

        float ratio = (float)PlayerHealth.Instance.currentHealth / (float)PlayerHealth.Instance.maxHealth;
        if (Mathf.Approximately(ratio, lastRatio)) return;
        lastRatio = ratio;

        // Kill previous tweens to avoid stacking / safeMode warnings
        if (healthBarFillImage != null) healthBarFillImage.DOKill();
        if (healthBarTrailingFillImage != null) healthBarTrailingFillImage.DOKill();

        // Fill main bar immediately
        if (healthBarFillImage != null)
            healthBarFillImage.DOFillAmount(ratio, 0.25f).SetEase(Ease.InOutSine);

        // Trailing bar with delay, only if assigned
        if (healthBarTrailingFillImage != null)
        {
            DOVirtual.DelayedCall(trailDelay, () =>
            {
                if (healthBarTrailingFillImage != null) // re-check for safety
                    healthBarTrailingFillImage.DOFillAmount(ratio, 0.3f).SetEase(Ease.InOutSine);
            });
        }
    }
}

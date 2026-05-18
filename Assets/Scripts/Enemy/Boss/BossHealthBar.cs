using UnityEngine;
using UnityEngine.UI;
using DG.Tweening;

public class BossHealthBar : MonoBehaviour
{
    [Header("Images")]
    [SerializeField] private Image slider;
    [SerializeField] private Image trail;

    [Header("Health")]
    [SerializeField] private float maxHealth = 100f;

    [Header("Tweens")]
    [SerializeField] private float fillTweenDuration = 0.25f;
    [SerializeField] private float trailTweenDuration = 0.3f;
    [SerializeField] private float trailDelay = 0.4f;

    private float currentHealth;
    private float lastRatio = 1f;

    void Start()
    {
        if (slider != null) slider.fillAmount = 1f;
        if (trail != null) trail.fillAmount = 1f;
        currentHealth = maxHealth;
        lastRatio = 1f;
    }

    public void SetMaxHealth(float max)
    {
        maxHealth = Mathf.Max(1f, max);
        currentHealth = Mathf.Clamp(currentHealth, 0f, maxHealth);
        UpdateInstantly();
    }

    public void SetHealth(float amount)
    {
        currentHealth = Mathf.Clamp(amount, 0f, maxHealth);
        float ratio = maxHealth > 0f ? currentHealth / maxHealth : 0f;

        if (Mathf.Approximately(ratio, lastRatio)) return;
        lastRatio = ratio;

        if (slider != null) DOTween.Kill(slider);
        if (trail != null) DOTween.Kill(trail);

        if (slider != null)
            slider.DOFillAmount(ratio, fillTweenDuration).SetEase(Ease.InOutSine);

        if (trail != null)
        {
            var delayed = DOVirtual.DelayedCall(trailDelay, () =>
            {
                if (trail != null)
                    trail.DOFillAmount(ratio, trailTweenDuration).SetEase(Ease.InOutSine);
            });
            delayed.SetId(trail);
        }
    }

    private void UpdateInstantly()
    {
        float ratio = maxHealth > 0f ? currentHealth / maxHealth : 0f;
        if (slider != null) { DOTween.Kill(slider); slider.fillAmount = ratio; }
        if (trail != null)  { DOTween.Kill(trail);  trail.fillAmount = ratio;  }
        lastRatio = ratio;
    }

    private void OnDisable()
    {
        if (slider != null) DOTween.Kill(slider);
        if (trail != null) DOTween.Kill(trail);
    }
}
using UnityEngine;
using UnityEngine.EventSystems;
using TMPro;
using DG.Tweening;

public class ButtonHoverChevron : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
{
    [SerializeField] private GameObject leftChevron;
    [SerializeField] private GameObject rightChevron;

    [Header("UI")]
    public TextMeshProUGUI text;

    [Header("Scale")]
    public float hoverScale = 1.1f;
    public float tweenDuration = 0.15f;

    [Header("Colors")]
    public Color normalColor = Color.gray;
    public Color hoverColor = Color.white;

    [Header("Glow")]
    public float normalGlow = 0.5f;
    public float hoverGlow = 1f;

    private Vector3 originalScale;
    private Material mat;

    private void Start()
    {
        leftChevron.SetActive(false);
        rightChevron.SetActive(false);

        originalScale = text.transform.localScale;
        mat = text.fontMaterial;

        text.color = normalColor;
        SetGlow(normalGlow);
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        leftChevron.SetActive(true);
        rightChevron.SetActive(true);

        // Kill previous tweens to avoid stacking / safeMode warnings
        text.transform.DOKill();
        text.DOKill();

        // Scale
        text.transform.DOScale(originalScale * hoverScale, tweenDuration).SetEase(Ease.OutBack).SetUpdate(true);

        // Color
        text.DOColor(hoverColor, tweenDuration).SetUpdate(true);

        // Glow
        DOTween.To(() => GetGlow(), x => SetGlow(x), hoverGlow, tweenDuration).SetUpdate(true); // la documentation est trop dure à comprendre pour juste un glow
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        leftChevron.SetActive(false);
        rightChevron.SetActive(false);

        text.transform.DOKill();
        text.DOKill();

        // Scale back
        text.transform.DOScale(originalScale, tweenDuration).SetEase(Ease.OutBack).SetUpdate(true);

        // Color back
        text.DOColor(normalColor, tweenDuration).SetUpdate(true);

        // Glow back
        DOTween.To(() => GetGlow(), x => SetGlow(x), normalGlow, tweenDuration).SetUpdate(true);
    }

    float GetGlow()
    {
        return mat.GetFloat(ShaderUtilities.ID_GlowPower);
    }

    void SetGlow(float value)
    {
        mat.SetFloat(ShaderUtilities.ID_GlowPower, value);
    }
}

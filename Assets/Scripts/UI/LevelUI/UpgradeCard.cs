using UnityEngine;
using UnityEngine.EventSystems;
using DG.Tweening;
using System;
using UnityEngine.UI;

public class UpgradeCard : MonoBehaviour, IPointerClickHandler, IPointerEnterHandler, IPointerExitHandler
{
    private bool flipped = false;
    public Action OnCardClicked;
    public Image overlay;
    public Image frontCard;
    public Image backCard;
    public Image icon;
    private float targetAlpha;
    private float darkOpacity = 100;
    private RectTransform rt;
    private float baseScale = 22.5f;
    private float targetScale = 24f;

    private Tween bringCard;
    private Tween rotationTween;
    private Tween alphaTween;
    private Tween scaleTween;
    private Tween delayedFlipTween;

    private void Awake()
    {
        rt = GetComponent<RectTransform>();

        if (overlay == null)
            overlay = GetComponentInChildren<Image>();

        if (overlay != null)
            overlay.raycastTarget = true;

        if (frontCard == null) frontCard = transform.Find("FrontCard")?.GetComponent<Image>();
        
        if (backCard == null) backCard = transform.Find("BackCard")?.GetComponent<Image>();

        targetAlpha = darkOpacity;
        SetAlpha(darkOpacity);

        if (overlay != null)
            overlay.enabled = true;

    }

    private void OnEnable()
    {   bringCard?.Kill();
        rotationTween?.Kill();
        alphaTween?.Kill();
        scaleTween?.Kill();
        delayedFlipTween?.Kill();
        transform.localRotation = Quaternion.Euler(0, 180f, 0);
        flipped = false;
        rt.localScale = new Vector3(baseScale, baseScale, baseScale);
        targetAlpha = darkOpacity;
        SetAlpha(darkOpacity);
    }

    private void Update()
    {
        if (alphaTween != null && alphaTween.IsPlaying())
            return;

        float currentAlpha = overlay != null ? overlay.color.a : 0f;
        float normalizedTarget = targetAlpha > 1f ? targetAlpha / 255f : targetAlpha;
        float newAlpha = Mathf.Lerp(currentAlpha, normalizedTarget, 0.2f);
        SetAlpha(newAlpha);
    }

    public void PlayEntrance()
    {
        bringCard?.Kill();
        delayedFlipTween?.Kill();
        rotationTween?.Kill();
        
        // Reset l'état de la carte avant l'animation
        transform.localRotation = Quaternion.Euler(0, 180f, 0);
        flipped = false;

        Vector2 target = new Vector2(rt.anchoredPosition.x, 0f);   
        Vector2 start = new Vector2(target.x, target.y - 350f);          
        rt.anchoredPosition = start;
        bringCard = rt.DOAnchorPos(target, 0.25f).SetUpdate(true);
        delayedFlipTween = DOVirtual.DelayedCall(0.25f, FlipCard).SetUpdate(true);
    }

    public void OnPointerClick(PointerEventData eventData)
    {
        if (eventData.button == PointerEventData.InputButton.Left && flipped)
        {
            OnCardClicked?.Invoke();
        }
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        if (overlay == null)
            return;

        if (flipped){
            targetAlpha = 0f;
            overlay.enabled = true;
            alphaTween?.Kill();
            alphaTween = overlay.DOFade(0f, 0.25f).SetUpdate(true);
            alphaTween.OnComplete(() => alphaTween = null);


            scaleTween?.Kill();
            scaleTween = rt.DOScale(new Vector3(targetScale, targetScale, targetScale), 0.25f).SetUpdate(true);
            scaleTween.OnComplete(() => alphaTween = null);
        }
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        if (overlay == null)
            return;

        if (flipped){
            targetAlpha = darkOpacity;
            alphaTween?.Kill();
            float normalizedDark = darkOpacity > 1f ? darkOpacity / 255f : darkOpacity;
            alphaTween = overlay.DOFade(normalizedDark, 0.25f).SetUpdate(true);
            alphaTween.OnComplete(() => alphaTween = null);

            scaleTween?.Kill();
            scaleTween = rt.DOScale(new Vector3(baseScale, baseScale, baseScale), 0.25f).SetUpdate(true);
            scaleTween.OnComplete(() => alphaTween = null);
        }
    }

    public void FlipCard()
    {
        rotationTween?.Kill();
        float targetAngle = flipped ? 180f : 0f;
        rotationTween = transform.DORotate(new Vector3(0, targetAngle, 0), 0.25f).SetUpdate(true);
        flipped = !flipped;
    }

    private void SetAlpha(float alpha)
    {
        if (overlay == null)
            return;

        if (alpha > 1f)
            alpha = alpha / 255f;

        alpha = Mathf.Clamp01(alpha);

        Color c = overlay.color;
        c.a = alpha;
        overlay.color = c;
    }

    public void SetCardColors(Color32 clr)
    {
        frontCard.color = clr;
        backCard.color = clr;
        icon.color = clr;
    }

    public void ChangeIcon(Sprite newSprite)
    {
        icon.sprite = newSprite;
    }

    private void OnDestroy()
    {
        bringCard?.Kill();
        rotationTween?.Kill();
        alphaTween?.Kill();
        scaleTween?.Kill();
        delayedFlipTween?.Kill();
    }
}
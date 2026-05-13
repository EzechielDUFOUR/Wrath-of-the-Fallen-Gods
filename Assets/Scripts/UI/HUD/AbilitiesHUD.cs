using UnityEngine;
using UnityEngine.UI;
using System.Collections.Generic;

public class AbilitiesHUD : MonoBehaviour
{
    [SerializeField] private Image ImgToFill, GlowToFill;
    [SerializeField] private Sprite lockImg;
    [SerializeField] private Image LogoContainer;
    [SerializeField] private bool isMainAbility;
    [SerializeField] private List<Image> ImagesToMakeTransparent;

    private DivinityData current;
    private Material glowMat;
    private AbilityHandler abilityHandler;
    private int slot;
    private DivinityData cachedDivinity;

    void Start()
    {
        slot = isMainAbility ? 1 : 2;
        ResolveHandler();
        glowMat = GlowToFill.material;
        Color currentGlow = glowMat.GetColor("_GlowColor");
        RefreshDivinity(true);    
    }

    void Update()
    {
        if (abilityHandler == null)
        {
            ResolveHandler();
        }

        RefreshDivinity(false);

        if (ImgToFill != null && GlowToFill != null)
        {
            ImgToFill.fillAmount = abilityHandler != null ? abilityHandler.GetCooldownFill(slot) : 0f;
            // GlowToFill.fillAmount = abilityHandler != null ? abilityHandler.GetCooldownFill(slot) : 0f;
            if(ImgToFill.fillAmount == 1)
            {
                GlowToFill.fillAmount = 1;
                foreach(var i in ImagesToMakeTransparent)
                {
                    Color tempColor = i.color;
                    tempColor.a = 1f;
                    i.color = tempColor;
                }
            }
            else
            {
                GlowToFill.fillAmount = 0;
                foreach(var i in ImagesToMakeTransparent)
                {
                    Color tempColor = i.color;
                    tempColor.a = 0.3f;
                    i.color = tempColor;
                }
            }
        }
    }

    private void ResolveHandler()
    {
        if (GameManager.Instance == null || GameManager.Instance.player == null) return;
        abilityHandler = GameManager.Instance.player.GetComponent<AbilityHandler>();
    }

    private void RefreshDivinity(bool force)
    {
        if (DivinityManager.Instance == null) return;
       
        if (isMainAbility)
        {
            current = DivinityManager.Instance.mainDivinity;
        }
        else
        {
            current = DivinityManager.Instance.secondaryDivinity;
            if(DivinityManager.Instance.secondaryDivinity == null) LogoContainer.sprite = lockImg;
        }
        if (current == null) return;
        if (!force && current == cachedDivinity) return;

        cachedDivinity = current;

        if (LogoContainer != null)
        {
            LogoContainer.sprite = current.divinityLogo;
        }

        if (ImgToFill != null && GlowToFill != null)
        {
            ImgToFill.color = current.divinityColor;
            glowMat.SetColor("_GlowColor", current.divinityColor);
        }
    }
}

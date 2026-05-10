using UnityEngine;
using UnityEngine.UI;

public class AbilitiesHUD : MonoBehaviour
{
    [SerializeField] private Image ImgToFill;
    [SerializeField] private Image LogoContainer;
    [SerializeField] private bool isMainAbility;
    private AbilityHandler abilityHandler;
    private int slot;
    private DivinityData cachedDivinity;

    void Start()
    {
        slot = isMainAbility ? 1 : 2;
        ResolveHandler();
        RefreshDivinity(true);
    }

    void Update()
    {
        if (abilityHandler == null)
        {
            ResolveHandler();
        }

        RefreshDivinity(false);

        if (ImgToFill != null)
        {
            ImgToFill.fillAmount = abilityHandler != null ? abilityHandler.GetCooldownFill(slot) : 0f;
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

        DivinityData current = isMainAbility ? DivinityManager.Instance.mainDivinity : DivinityManager.Instance.secondaryDivinity;
        if (current == null) return;
        if (!force && current == cachedDivinity) return;

        cachedDivinity = current;

        if (LogoContainer != null)
        {
            LogoContainer.sprite = current.divinityLogo;
        }

        if (ImgToFill != null)
        {
            ImgToFill.color = current.divinityColor;
        }
    }
}

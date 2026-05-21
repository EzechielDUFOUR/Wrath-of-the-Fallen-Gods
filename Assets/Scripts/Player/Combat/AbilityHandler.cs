using System.Collections;
using UnityEngine;

public class AbilityHandler : MonoBehaviour
{
    private DivinityAbility ability1, ability2;
    private float timer1 = 0f, timer2 = 0f;
    private bool ability1Active = false, ability2Active = false;

    void Start()
    {
        RefreshAbilities();
    }

    void Update()
    {
        if (ability1 == null || ability2 == null)
        {
            RefreshAbilities();
        }

        timer1 += Time.deltaTime;
        timer2 += Time.deltaTime;
        if (Input.GetKeyDown(KeyCode.Q)){ // touche 'A' en AZERTY
            //Debug.Log("Try to use ability 1");
            if(ability1 != null && !ability1Active && timer1 >= ability1.cooldown / PlayerData.Instance.coefDuration)
            {
                StartCoroutine(RunAbility(ability1, 1));
                if (QuestManager.Instance != null) QuestManager.Instance.OnAbilityUsed();
            }
        }

        if (Input.GetKeyDown(KeyCode.F)){ // touche 'F' en AZERTY
            //Debug.Log("Try to use ability 1");
            if(ability2 != null && !ability2Active && timer2 >= ability2.cooldown / PlayerData.Instance.coefDuration)
            {
                StartCoroutine(RunAbility(ability2, 2));
                if (QuestManager.Instance != null) QuestManager.Instance.OnAbilityUsed();
            }
        }
    }

    private void RefreshAbilities()
    {
        if (DivinityManager.Instance == null) return;

        if (ability1 == null && DivinityManager.Instance.mainDivinity != null)
        {
            ability1 = DivinityManager.Instance.mainDivinity.ability;
        }

        if (ability2 == null && DivinityManager.Instance.secondaryDivinity != null)
        {
            ability2 = DivinityManager.Instance.secondaryDivinity.ability;
        }
    }

    private IEnumerator RunAbility(DivinityAbility ability, int slot)
    {
        if (slot == 1)
        {
            ability1Active = true;
            timer1 = 0f;
        }
        else
        {
            ability2Active = true;
            timer2 = 0f;
        }

        yield return ability.UseAbility(this);

        if (slot == 1)
        {
            timer1 = 0f;
            ability1Active = false;
        }
        else
        {
            timer2 = 0f;
            ability2Active = false;
        }
    }

    public float GetCooldownFill(int slot)
    {
        var divinity = slot == 1
        ? DivinityManager.Instance.mainDivinity
        : DivinityManager.Instance.secondaryDivinity;
        if (slot == 1)
        {
            if(ability1Active) return GetFillForActivated(ability1, timer1, ability1Active, divinity);
            else return GetFillForLoading(ability1, timer1, ability1Active);
        }

        if(ability2Active) return GetFillForActivated(ability2, timer2, ability2Active, divinity);
        else return GetFillForLoading(ability2, timer2, ability2Active);
    }

    // Retourne true si l'ability fournie est actuellement active
    public bool IsAbilityActive(DivinityAbility ability)
    {
        if (ability == null) return false;
        if (ability == ability1) return ability1Active;
        if (ability == ability2) return ability2Active;
        return false;
    }

    private static float GetFillForLoading(DivinityAbility ability, float timer, bool active)
    {
        if (ability == null) return 0f;
        if (active) return 0f;
        if (ability.cooldown / PlayerData.Instance.coefDuration <= 0f) return 1f;

        
        return Mathf.Clamp01(timer / ability.cooldown * PlayerData.Instance.coefDuration);
    }

    private static float GetFillForActivated(DivinityAbility ability, float timer, bool active, DivinityData divinity)
    {
        if(ability == null || !active) return 0f;
        if(ability.duration / PlayerData.Instance.coefDuration <= 0f) return 0f;

        switch (divinity.divinityName)
        {
            case Divinity.ZEUS:
                return Mathf.Clamp01(1f - (timer / ability.duration));
            case Divinity.ARTEMIS:
                return Mathf.Clamp01(1f - (timer / ability.duration * PlayerData.Instance.coefDuration));
            case Divinity.HERMES:
                return Mathf.Clamp01(1f - (timer / ability.duration * PlayerData.Instance.coefDuration));
            case Divinity.APOLLON:
                return Mathf.Clamp01(1f - (timer / ability.duration * PlayerData.Instance.coefDuration));
            default: 
                return Mathf.Clamp01(1f - (timer / (ability.duration * PlayerData.Instance.coefDuration)));
        }
    }
}
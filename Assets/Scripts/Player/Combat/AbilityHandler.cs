using UnityEngine;

public class AbilityHandler : MonoBehaviour
{
    private DivinityAbility ability1, ability2;
    private float timer1 = 0f, timer2 = 0f;

    void Start()
    {
        if(DivinityManager.Instance.mainDivinity.ability == null) return;
        ability1 = DivinityManager.Instance.mainDivinity.ability;
        
        if(DivinityManager.Instance.secondaryDivinity == null) return;
        if(DivinityManager.Instance.secondaryDivinity.ability == null) return;
        ability2 = DivinityManager.Instance.secondaryDivinity.ability;
    }

    void Update()
    {
        timer1 += Time.deltaTime;
        timer2 += Time.deltaTime;
        if (Input.GetKeyDown(KeyCode.Q)){ // touche 'A' en AZERTY
            //Debug.Log("Try to use ability 1");
            if(ability1 != null && timer1 >= ability1.cooldown)
            {
                ability1.UseAbility();
                timer1 = 0f;
            }
        }

        if (Input.GetKeyDown(KeyCode.F)){ // touche 'F' en AZERTY
            //Debug.Log("Try to use ability 1");
            if(ability2 != null && timer2 >= ability2.cooldown)
            {
                ability2.UseAbility();
                timer2 = 0f;
            }
        }
    }
}

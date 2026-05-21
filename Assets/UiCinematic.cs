using UnityEngine;

public class UiCinematic : MonoBehaviour
{
    
    [SerializeField] private GameObject UI; 
    [SerializeField] private GameObject stats; 
    [SerializeField] private GameObject HUD; 
    [SerializeField] private GameObject QUEST; 
    [SerializeField] private GameObject Interaction; 
    private bool isEnabled = true; 
    void Update()
    {
        
        if (Input.GetKeyDown(KeyCode.F1))
        {
            
            isEnabled = !isEnabled; 
            
            UpdateUI(isEnabled);
        }
    }

    void UpdateUI(bool state)
    {
        if (UI != null)
        {
            stats.SetActive(state);
            HUD.SetActive(state);
            QUEST.SetActive(state);
            Interaction.SetActive(state); 
        }
    }
}
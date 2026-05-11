using UnityEngine;
using TMPro;

public class StatsMenu : MonoBehaviour
{
    [Header("Éléments de l'UI")]
    public GameObject statsPanel;
    public TextMeshProUGUI healthText;
    public TextMeshProUGUI strengthText;

    [Header("Stats du Joueur (Exemple)")]
    public int currentHealth = 100;
    public int currentStrength = 15;

    void Update()
    {
        // 1. Quand le joueur ENFONCE la touche TAB
        if (Input.GetKeyDown(KeyCode.Tab))
        {
            statsPanel.SetActive(true); // On affiche le menu
            UpdateStatsUI();            // On met à jour les valeurs
        }

        // 2. Quand le joueur RELÂCHE la touche TAB
        else if (Input.GetKeyUp(KeyCode.Tab))
        {
            statsPanel.SetActive(false); // On cache le menu
        }
    }

    void UpdateStatsUI()
    {
        if(healthText != null) healthText.text = "Santé : " + currentHealth.ToString();
        if(strengthText != null) strengthText.text = "Force : " + currentStrength.ToString();
    }
}
using UnityEngine;
using TMPro;

public class KillCounter : MonoBehaviour
{
    private TextMeshProUGUI killCounter;
    private int kills;
    void Start()
    {
        killCounter = GetComponent<TextMeshProUGUI>();
        RefreshText();
    }

    void OnEnable()
    {
        EnemyHealth.OnEnemyDied += IncrementCounter;
    }

    void OnDisable()
    {
        EnemyHealth.OnEnemyDied -= IncrementCounter;
    }

    void IncrementCounter()
    {
        kills++;
        RefreshText();
    }

    void RefreshText()
    {
        if(killCounter != null) killCounter.text = "Kills : " + kills;
    }
}

using TMPro;
using UnityEngine;

public class RunStatsDisplay : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI displayText;
    [SerializeField] private KillCounter killCounter;
    [SerializeField] private Chrono chrono;

    void Awake()
    {
        if (displayText == null)
        {
            displayText = GetComponent<TextMeshProUGUI>();
        }
    }

    void Update()
    {
        if (displayText == null) return;

        int kills = killCounter != null ? killCounter.kills : 0;
        string timeText = chrono != null ? FormatTime(chrono.timer) : "00:00:00";

        displayText.text = $"Kills : {kills}\n\nTime : {timeText}";
    }

    private static string FormatTime(float timer)
    {
        int totalSeconds = Mathf.FloorToInt(timer);
        int hours = totalSeconds / 3600;
        int minutes = (totalSeconds % 3600) / 60;
        int seconds = totalSeconds % 60;

        return $"{hours:D2}:{minutes:D2}:{seconds:D2}";
    }

    // j'ai remis les kills et le chrono ensemble pouur que ce soit plus simple d'ajouter le script sur le tmp sans placeholder zarb
}
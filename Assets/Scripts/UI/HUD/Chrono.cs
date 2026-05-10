using UnityEngine;
using TMPro;

public class Chrono : MonoBehaviour
{
    public float timer;
    private TextMeshProUGUI chronoText;
    void Start()
    {
        chronoText = GetComponent<TextMeshProUGUI>();
        timer = 0f;
    }

    void Update()
    {
        timer += Time.deltaTime;
        chronoText.text = FormatTime(timer);
    }

    string FormatTime(float timer)
    {
        int totalSeconds = Mathf.FloorToInt(timer);
        int hours = totalSeconds / 3600;
        int minutes = (totalSeconds % 3600) / 60;
        int seconds = totalSeconds % 60;
        
        return $"{hours:D2}:{minutes:D2}:{seconds:D2}";
    }
}

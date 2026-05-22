using UnityEngine;
using TMPro;

public class Chrono : MonoBehaviour
{
    public float timer;
    [SerializeField] private PrefabPlacer prefabPlacer;
    private TextMeshProUGUI chronoText;
    private bool isInitialized = false;

    void OnEnable() {prefabPlacer.OnPlayerSpawned += InitializeChrono; }
    void OnDisable() {prefabPlacer.OnPlayerSpawned -= InitializeChrono; }
    
    void InitializeChrono()
    {
        chronoText = GetComponent<TextMeshProUGUI>();
        timer = 0f;
        isInitialized = true;
    }

    void Update()
    {
        if(!isInitialized) return;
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

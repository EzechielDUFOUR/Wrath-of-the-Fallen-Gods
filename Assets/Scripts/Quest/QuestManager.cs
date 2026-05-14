using UnityEngine;
using System;

public class QuestManager : MonoBehaviour
{
    public static QuestManager Instance { get; private set; }

    public event Action OnQuestUpdated;

    public bool hasFoundJar = false;
    public bool hasFoundTomb = false;
    public int statuesFound = 0;
    public bool hasFoundPortal = false;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
    }

    private void Start()
    {
        UpdateQuestUI();
    }

    public void OnJarInteracted()
    {
        if (!hasFoundJar)
        {
            hasFoundJar = true;
            UpdateQuestUI();
        }
    }

    public void OnTombInteracted()
    {
        if (!hasFoundTomb)
        {
            hasFoundTomb = true;
            UpdateQuestUI();
        }
    }

    public void OnStatueInteracted()
    {
        if (statuesFound < 2)
        {
            statuesFound++;
            UpdateQuestUI();
        }
    }

    public void OnBossPortalInteracted()
    {
        if (!hasFoundPortal)
        {
            hasFoundPortal = true;
            UpdateQuestUI();
        }
    }

    private void UpdateQuestUI()
    {
        OnQuestUpdated?.Invoke();
    }
    
    public string GetCurrentQuestText()
    {
        if (!hasFoundJar)
            return "Smash an ancient jar to find provisions";
        if (!hasFoundTomb)
            return "Awaken the forgotten enemy slumbering in a tomb";
        if (statuesFound < 2)
            return $"Pray at divine statues to unlock your secondary skill ({statuesFound}/2)";
        if (!hasFoundPortal)
            return "You are prepared. Enter the Boss Portal to face your destiny";
        
        return "Quest Completed";
    }
}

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
    public bool hasViewedStats = false;
    public bool hasUsedAbility = false;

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

    public void OnStatsViewed()
    {
        if (!hasViewedStats)
        {
            hasViewedStats = true;
            UpdateQuestUI();
        }
    }

    public void OnAbilityUsed()
    {
        if (!hasUsedAbility)
        {
            hasUsedAbility = true;
            UpdateQuestUI();
        }
    }

    private void UpdateQuestUI()
    {
        OnQuestUpdated?.Invoke();
    }
    
    private string GetMainDivinityDisplayName()
    {
        if (DivinityManager.Instance == null || DivinityManager.Instance.mainDivinity == null) return null;
        var enumValue = DivinityManager.Instance.mainDivinity.divinityName;
        var members = enumValue.GetType().GetMember(enumValue.ToString());
        if (members != null && members.Length > 0)
        {
            var attrs = members[0].GetCustomAttributes(typeof(System.ComponentModel.DescriptionAttribute), false);
            if (attrs != null && attrs.Length > 0)
            {
                return ((System.ComponentModel.DescriptionAttribute)attrs[0]).Description;
            }
        }

        string s = enumValue.ToString().ToLowerInvariant();
        return System.Globalization.CultureInfo.CurrentCulture.TextInfo.ToTitleCase(s);
    }

    public string GetCurrentQuestText()
    {
        if (!hasViewedStats)
            return "Press tab to see how weak you are";

        if (!hasUsedAbility)
        {
            string divName = GetMainDivinityDisplayName();
            if (!string.IsNullOrEmpty(divName))
                return $"Call upon {divName} and put their power to the test in combat";
            return "Invoke one of your abilities to test the powers granted to you";
        }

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

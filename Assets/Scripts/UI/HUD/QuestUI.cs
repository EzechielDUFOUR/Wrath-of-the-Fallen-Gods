using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class QuestUI : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI questText;


    private void Start()
    {
        if (QuestManager.Instance != null)
        {
            QuestManager.Instance.OnQuestUpdated += UpdateQuestText;
            UpdateQuestText();
        }
        else
        {
            Debug.LogWarning("QuestManager instance not found in scene.");
        }
    }

    private void OnDestroy()
    {
        if (QuestManager.Instance != null)
        {
            QuestManager.Instance.OnQuestUpdated -= UpdateQuestText;
        }
    }

    private void UpdateQuestText()
    {
        if (questText != null)
        {
            questText.text = QuestManager.Instance.GetCurrentQuestText();
        }
    }
}

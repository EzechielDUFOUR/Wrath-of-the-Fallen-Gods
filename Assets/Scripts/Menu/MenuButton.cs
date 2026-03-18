using UnityEngine;
using UnityEngine.UI;

public class MenuButton : MonoBehaviour
{
    [SerializeField] private MenuActionType actionType;
    private Button button;

    void Awake()
    {
        button = GetComponent<Button>();
        button.onClick.AddListener(ButtonAction);
    }

    void ButtonAction()
    {
        GameEvents.Instance.TriggerMenuButton(actionType);
    }
}

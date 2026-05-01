using UnityEngine;
using System;
using System.Collections.Generic;
using UnityEngine.UI;

public enum UIActionType { ShowMenu, HideMenu, LoadScene, ChangeState, Quit }

[Serializable]
public struct UIAction
{
    public UIActionType type;
    public string menuId;
    public string sceneName;
    public GameEvents.GameState gameState;
}

public class UIButtonAction : MonoBehaviour
{
    [SerializeField] private List<UIAction> actions;

    void Awake()
    {
        var button = GetComponent<Button>();
        button.onClick.AddListener(() => UIActionRouter.Instance.Execute(actions));
    }
}
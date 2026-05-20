using UnityEngine;
using System;

public enum MenuActionType
{
    Play,
    Settings,
    Exit
    
    // Credits ?
}

public class GameEvents : MonoBehaviour
{
    public static GameEvents Instance {get; private set;}
    public event Action<GameState> OnStateChange;
    public event Action<MenuActionType> OnMenuButtonClicked;
    public enum GameState{Gameplay, LevelUp, Pause, GameOver, Menu, Selection, Win}

    void Awake()
    {
        if(Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
    }

    public void ChangeState(GameState newState)
    {
        OnStateChange?.Invoke(newState);
    }

    public void TriggerMenuButton (MenuActionType actionType)
    {
        OnMenuButtonClicked?.Invoke(actionType);
    }
}
using UnityEngine;
using System;

public class GameEvents : MonoBehaviour
{
    public static GameEvents Instance {get; private set;}
    public event Action<GameState> OnStateChange;
    public enum GameState{Gameplay, LevelUp, Pause, GameOver, Lobby}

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
}

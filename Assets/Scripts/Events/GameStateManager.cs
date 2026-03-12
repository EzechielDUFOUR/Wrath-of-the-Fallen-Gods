using UnityEngine;

public class GameStateManager : MonoBehaviour
{

    void OnEnable()
    {
        GameEvents.Instance.OnStateChange += HandleStateChange;
    }

    void OnDisable()
    {
        GameEvents.Instance.OnStateChange -= HandleStateChange;
    }

    void Start()
    {
        GameEvents.Instance.ChangeState(GameEvents.GameState.Gameplay);
    }

    void HandleStateChange(GameEvents.GameState newState)
    {
        switch (newState)
        {
            case GameEvents.GameState.Gameplay:
                Time.timeScale = 1f;
                Cursor.lockState = CursorLockMode.Locked;
                Cursor.visible = false;
                break;

            case GameEvents.GameState.LevelUp:
                Time.timeScale = 0f;
                Cursor.lockState = CursorLockMode.None;
                Cursor.visible = true;
                break;

            case GameEvents.GameState.Pause:
                Time.timeScale = 0f;
                Cursor.lockState = CursorLockMode.None;
                Cursor.visible = true;
                break;

            case GameEvents.GameState.GameOver:
                Time.timeScale = 0f;
                Cursor.lockState = CursorLockMode.None;
                Cursor.visible = true;
                break;

            // Changement de samplescene pour le lobby ?
                
            // case GameEvents.GameState.Lobby:
            //     Time.timeScale = 0f;
            //     Cursor.lockState = CursorLockMode.None;
            //     Cursor.visible = false;
            //     break;
        }
    }
}

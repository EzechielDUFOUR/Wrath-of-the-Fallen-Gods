using UnityEngine;
using UnityEngine.SceneManagement;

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
        // GameEvents.Instance.ChangeState(GameEvents.GameState.Menu);
        // on commencera au menu
    }

    void HandleStateChange(GameEvents.GameState newState)
    {
        switch (newState)
        {
            case GameEvents.GameState.Gameplay:
                if (SceneManager.GetActiveScene().name != "GameScene")
                {
                    SceneManager.LoadScene("GameScene");
                }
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

            case GameEvents.GameState.Win:
                Time.timeScale = 0f;
                Cursor.lockState = CursorLockMode.None;
                Cursor.visible = true;
                break;

            case GameEvents.GameState.Menu:
                SceneManager.LoadScene("MenuScene");
                Time.timeScale = 1f;
                Cursor.lockState = CursorLockMode.None;
                Cursor.visible = true;
                break;

            case GameEvents.GameState.Selection:
                SceneManager.LoadScene("SelectionScene");
                Time.timeScale = 1f;
                Cursor.lockState = CursorLockMode.None;
                Cursor.visible = true;
                break;
        }
    }
}

using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenuManager : MonoBehaviour
{
    void OnEnable()
    {
        GameEvents.Instance.OnMenuButtonClicked += HandleMenuAction;
    }

    void OnDisable()
    {
        GameEvents.Instance.OnMenuButtonClicked -= HandleMenuAction;
    }

    private void HandleMenuAction(MenuActionType actionType)
    {
        switch (actionType)
        {
            case MenuActionType.Play:
                GameEvents.Instance.ChangeState(GameEvents.GameState.Gameplay);
                SceneManager.LoadScene("GameScene");
                // SceneManager.UnloadSceneAsync("MenuScene");
                break;
            case MenuActionType.Settings:
                //...
                break;
            case MenuActionType.Exit:
                //...
                break;
        }
    }
}

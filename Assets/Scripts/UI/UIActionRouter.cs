using UnityEngine;
using System.Collections.Generic;
using UnityEngine.SceneManagement;
public class UIActionRouter : MonoBehaviour
{
    public static UIActionRouter Instance { get; private set; }
    [SerializeField] private MenuRegistry menuRegistry;

    void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
    }
    public void Execute(IEnumerable<UIAction> actions)
    {
        foreach (var action in actions)
        {
            switch (action.type)
            {
                case UIActionType.ShowMenu: menuRegistry.Show(action.menuId); break;
                case UIActionType.HideMenu: menuRegistry.Hide(action.menuId); break;
                case UIActionType.LoadScene: SceneManager.LoadScene(action.sceneName); break;
                case UIActionType.ChangeState: GameEvents.Instance.ChangeState(action.gameState); break;
                case UIActionType.Quit: Application.Quit(); break;
            }
        }
    }
}
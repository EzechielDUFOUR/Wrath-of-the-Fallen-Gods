using UnityEngine;

public class PauseInput : MonoBehaviour
{
    private GameEvents.GameState currentState = GameEvents.GameState.Menu;
    [SerializeField] private GameObject pauseMenu;

    void OnEnable()
    {
        if (GameEvents.Instance != null) GameEvents.Instance.OnStateChange += OnStateChange;
    }
    void OnDisable()
    {
        if (GameEvents.Instance != null) GameEvents.Instance.OnStateChange -= OnStateChange;
    }

    private void OnStateChange(GameEvents.GameState state) => currentState = state;

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            if (currentState == GameEvents.GameState.Gameplay)
            {
                GameEvents.Instance?.ChangeState(GameEvents.GameState.Pause);
                pauseMenu.SetActive(true);
            }

            else if (currentState == GameEvents.GameState.Pause)
            {
                GameEvents.Instance?.ChangeState(GameEvents.GameState.Gameplay);
                pauseMenu.SetActive(false);
            }

        }
    }
}
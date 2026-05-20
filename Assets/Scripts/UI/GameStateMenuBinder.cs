using UnityEngine;

public class GameStateMenuBinder : MonoBehaviour
{
    [SerializeField] private MenuRegistry menuRegistry;

    void OnEnable()
    {
        GameEvents.Instance.OnStateChange += HandleStateChange;
    }

    void OnDisable()
    {
        GameEvents.Instance.OnStateChange -= HandleStateChange;
    }

    private void HandleStateChange(GameEvents.GameState state)
    {
        if (state == GameEvents.GameState.GameOver)
            menuRegistry.Show("GameOver");
        else
            menuRegistry.Hide("GameOver");
            
        if (state == GameEvents.GameState.Win)
            menuRegistry.Show("Win");
        else
            menuRegistry.Hide("Win");
    }
}

using UnityEngine;

public class LevelUpUI : MonoBehaviour
{
    [SerializeField] private GameObject levelUpMenu;
    [SerializeField] private DropTable upgradesTable;

    void Start()
    {
        levelUpMenu.SetActive(false);
    }

    void OnEnable()
    {
        GameEvents.Instance.OnStateChange += HandleStateChange;
    }

    void OnDisable()
    {
        GameEvents.Instance.OnStateChange -= HandleStateChange;
    }

    void HandleStateChange(GameEvents.GameState newState)
    {
        if(newState == GameEvents.GameState.LevelUp)
        {
            // On affiche le menu
            levelUpMenu.SetActive(true);
        }
        else
        {
            levelUpMenu.SetActive(false);
        }
    }

    public void OnContinueButtonClicked()
    {
        GameEvents.Instance.ChangeState(GameEvents.GameState.Gameplay);
    }

    void RollUpgrades()
    {
        upgradesTable.Roll();
    }
}

// Soit on est en GameState LevelUp et on affiche le menu ; soit on ne l'est pas et on ne l'affiche pas.


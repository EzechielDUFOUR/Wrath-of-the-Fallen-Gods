using UnityEngine;

public class SelectionButton : MonoBehaviour
{
    public GameData data;
    public RotateStatue rotateStatue;

    public void OnClickSelect()
    {
        data.selectedDivinity = rotateStatue.ConfirmSelection();
        UnityEngine.SceneManagement.SceneManager.LoadScene("GameScene");
    }
}
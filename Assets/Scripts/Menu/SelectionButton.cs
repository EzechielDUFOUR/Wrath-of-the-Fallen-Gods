using UnityEngine;

public class SelectionButton : MonoBehaviour
{
    public GameData data;
    public DivinityData divinity;

    public void OnClickSelect()
    {
        data.selectedDivinity = divinity;
        UnityEngine.SceneManagement.SceneManager.LoadScene("GameScene");
    }
}
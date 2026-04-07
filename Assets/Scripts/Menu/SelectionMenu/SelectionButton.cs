using UnityEngine;
using UnityEngine.UI;

public class SelectionButton : MonoBehaviour
{
    public GameData data;
    public RotateStatue rotateStatue;
    public ChangeSelectedWeapon weaponSelector;
    private int step = 0;
    private Transform mainCamera;

    void Start()
    {
        mainCamera = Camera.main.transform;
    }

    public void OnClickSelect()
    {
        if(step == 0)
        {
            rotateStatue.ConfirmSelection();
            SwitchToWeaponMode();
            step++;
        }
        else if(step == 1)
        {
            weaponSelector.ConfirmSelection();
            UnityEngine.SceneManagement.SceneManager.LoadScene("GameScene");
        }
    }

    private void SwitchToWeaponMode()
    {
        Button prevButton = rotateStatue.prevButton;
        Button nextButton = rotateStatue.nextButton;

        prevButton.onClick.RemoveAllListeners();
        prevButton.onClick.AddListener(() => weaponSelector.SwitchWeapons(-1));

        nextButton.onClick.RemoveAllListeners();
        nextButton.onClick.AddListener(() => weaponSelector.SwitchWeapons(1));

        var cameraController = mainCamera.GetComponent<CameraController>();
        cameraController.MoveCamera(cameraController.targetPosition);
    }
}
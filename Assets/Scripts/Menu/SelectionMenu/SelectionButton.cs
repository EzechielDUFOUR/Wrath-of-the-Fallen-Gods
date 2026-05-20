using UnityEngine;
using UnityEngine.UI;

public class SelectionButton : MonoBehaviour
{
    public GameData data;
    public ChangeSelectedStatue ChangeSelectedStatue;
    public ChangeSelectedWeapon weaponSelector;
    public GameObject inputUsername;
    private int step = 0;
    private Transform mainCamera;

    void Start()
    {
        inputUsername.SetActive(false);
        mainCamera = Camera.main.transform;
    }

    public void OnClickSelect()
    {
        if(step == 0)
        {
            ChangeSelectedStatue.ConfirmSelection();
            SwitchToWeaponMode();
            step++;
        }
        else if(step == 1)
        {
            weaponSelector.ConfirmSelection();
            inputUsername.SetActive(true);
        }
    }

    private void SwitchToWeaponMode()
    {
        Button prevButton = ChangeSelectedStatue.prevButton;
        Button nextButton = ChangeSelectedStatue.nextButton;

        prevButton.onClick.RemoveAllListeners();
        prevButton.onClick.AddListener(() => weaponSelector.SwitchWeapons(-1));

        nextButton.onClick.RemoveAllListeners();
        nextButton.onClick.AddListener(() => weaponSelector.SwitchWeapons(1));

        var cameraController = mainCamera.GetComponent<CameraController>();
        cameraController.MoveCamera(cameraController.targetPosition);
        weaponSelector.UpdateCurrentInfo();
    }
}
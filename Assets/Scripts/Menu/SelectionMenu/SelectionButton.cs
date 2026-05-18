using UnityEngine;
using UnityEngine.UI;

public class SelectionButton : MonoBehaviour
{
    public GameData data;
    public ChangeSelectedStatue ChangeSelectedStatue;
    public ChangeSelectedWeapon weaponSelector;
    [SerializeField] private FadeManager fadeManager;
    private int step = 0;
    private Transform mainCamera;

    void Start()
    {
        mainCamera = Camera.main.transform;
        if (fadeManager == null) fadeManager = FindAnyObjectByType<FadeManager>();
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

            if (fadeManager != null)
            {
                fadeManager.nomDeLaSceneSuivante = "GameScene";
                fadeManager.LancerLeFondu();
            }
            else
            {
                UnityEngine.SceneManagement.SceneManager.LoadScene("GameScene");
            }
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
    }
}
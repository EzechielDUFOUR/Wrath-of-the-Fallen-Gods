using UnityEngine;
using UnityEngine.UI;
using DG.Tweening;

public class SelectionButton : MonoBehaviour
{
    public GameData data;
    public ChangeSelectedStatue ChangeSelectedStatue;
    public ChangeSelectedWeapon weaponSelector;
    public GameObject inputUsername;
    private int step = 0;
    private Transform mainCamera;
    private CameraController cameraController;

    [SerializeField] private CanvasGroup selectionGroup;
    [SerializeField] private CanvasGroup usernameGroup;
    [SerializeField] private float uiFadeDuration = 0.25f, usernameFadeDuration = 3f;

    void Start()
    {
        inputUsername.SetActive(false);
        mainCamera = Camera.main.transform;
        cameraController = mainCamera.GetComponent<CameraController>();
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

            cameraController.MoveCameraForUsernameInput(cameraController.targetUsername);
            FadeOutUI();
            FadeInUI(); 
        }
    }

    private void FadeOutUI()
    {
        if (selectionGroup == null) return;
        selectionGroup.blocksRaycasts = false;
        selectionGroup.gameObject.SetActive(true);
        selectionGroup.DOFade(0f, uiFadeDuration).SetEase(Ease.InOutCubic);
    }

    private void FadeInUI()
    {
        if (usernameGroup == null) return;
        usernameGroup.gameObject.SetActive(true);
        usernameGroup.alpha = 0f;              // <- important
        usernameGroup.blocksRaycasts = false;
        usernameGroup.DOFade(1f, usernameFadeDuration).SetDelay(0.5f).SetEase(Ease.InOutCubic)
                    .OnComplete(() => usernameGroup.blocksRaycasts = true);
    }

    private void SwitchToWeaponMode()
    {
        Button prevButton = ChangeSelectedStatue.prevButton;
        Button nextButton = ChangeSelectedStatue.nextButton;

        prevButton.onClick.RemoveAllListeners();
        prevButton.onClick.AddListener(() => weaponSelector.SwitchWeapons(-1));

        nextButton.onClick.RemoveAllListeners();
        nextButton.onClick.AddListener(() => weaponSelector.SwitchWeapons(1));

        cameraController.MoveCamera(cameraController.targetPosition);
        weaponSelector.UpdateCurrentInfo();
    }
}
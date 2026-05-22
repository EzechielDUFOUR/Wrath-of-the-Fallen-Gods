using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UnityEngine.EventSystems;
using DG.Tweening;

public class SelectionButton : MonoBehaviour
{
    public GameData data;
    public ChangeSelectedStatue ChangeSelectedStatue;
    public ChangeSelectedWeapon weaponSelector;
    public GameObject inputUsername;
    public GameObject scroll;
    private int step = 0;
    private Transform mainCamera;
    private CameraController cameraController;

    [SerializeField] private CanvasGroup selectionGroup;
    [SerializeField] private CanvasGroup usernameGroup;
    [SerializeField] private float uiFadeDuration = 0.25f, usernameFadeDuration = 3f;
    [SerializeField] private float scrollOpenAnimationDuration = 0.6f; // fallback duration if Animator state info is unavailable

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
                    .OnComplete(() => { usernameGroup.blocksRaycasts = true; StartCoroutine(OpenScrollAndFocus()); });
    }

    private System.Collections.IEnumerator OpenScrollAndFocus()
    {
        if (scroll == null) yield break;

        scroll.SetActive(true);
        Animator anim = scroll.GetComponent<Animator>();
        if (anim != null)
        {
            anim.SetTrigger("Open");
            // Try to wait until the current state finishes, otherwise fallback to timeout
            float timer = 0f;
            float timeout = scrollOpenAnimationDuration + 0.1f;
            // wait one frame so animator state updates
            yield return null;
            while (timer < timeout)
            {
                if (anim.runtimeAnimatorController == null) break;
                if (!anim.IsInTransition(0))
                {
                    var state = anim.GetCurrentAnimatorStateInfo(0);
                    if (state.normalizedTime >= 1f) break;
                }
                timer += Time.deltaTime;
                yield return null;
            }
        }
        else
        {
            yield return new WaitForSeconds(scrollOpenAnimationDuration);
        }

        // Find TMP_InputField and focus it so the user can type immediately
        var tmp = inputUsername != null ? inputUsername.GetComponentInChildren<TMP_InputField>() : null;
        if (tmp != null)
        {
            if (EventSystem.current != null) EventSystem.current.SetSelectedGameObject(tmp.gameObject);
            tmp.Select();
            tmp.ActivateInputField();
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

        cameraController.MoveCamera(cameraController.targetPosition);
        weaponSelector.UpdateCurrentInfo();
    }
}
using UnityEngine;
using DG.Tweening;
using UnityEngine.UI;

public class CameraController : MonoBehaviour
{
    public Transform targetPosition, targetUsername;
    [SerializeField] private float duration, durationForUsername;
    [SerializeField] private Button prevButton, nextButton, selectButton;
    private bool isAnimating;

    private void SetButtonsInteractable(bool value)
    {
        if (prevButton != null) prevButton.interactable = value;
        if (nextButton != null) nextButton.interactable = value;
        if (selectButton != null) selectButton.interactable = value;
    }

    public void MoveCamera(Transform finalPosition)
    {
        if(isAnimating) return;
        isAnimating = true;
        SetButtonsInteractable(false);
        transform.DOMove(finalPosition.position, duration).SetEase(Ease.InOutCubic).OnComplete(() => {SetButtonsInteractable(true); isAnimating = false;});
    }

    public void MoveCameraForUsernameInput(Transform finalPosition)
    {
        if(isAnimating) return;
        isAnimating = true;
        SetButtonsInteractable(false);
        
        Sequence seq = DOTween.Sequence();
        seq.Append(transform.DOMove(finalPosition.position, durationForUsername).SetEase(Ease.InOutCubic));
        seq.Join(transform.DORotate(finalPosition.eulerAngles, durationForUsername).SetEase(Ease.InOutCubic));
        seq.OnComplete(() =>
        {
            SetButtonsInteractable(true);
            isAnimating = false;
        });
    }
}

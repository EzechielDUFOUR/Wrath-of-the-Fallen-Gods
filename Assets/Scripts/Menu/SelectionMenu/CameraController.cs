using UnityEngine;
using DG.Tweening;
using UnityEngine.UI;

public class CameraController : MonoBehaviour
{
    public Transform targetPosition;
    [SerializeField] private float duration;
    [SerializeField] private Button prevButton, nextButton, selectButton;
    private bool isAnimating;

    void Update()
    {
        
    }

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
}

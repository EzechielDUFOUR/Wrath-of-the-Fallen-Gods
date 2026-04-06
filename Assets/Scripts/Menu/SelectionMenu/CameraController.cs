using UnityEngine;
using DG.Tweening;
using UnityEngine.UI;

public class CameraController : MonoBehaviour
{
    public Transform targetPosition;
    [SerializeField] private float duration;
    public bool isAnimating = false;
    [SerializeField] private Button prevButton, nextButton, selectButton;

    void Update()
    {
        if (isAnimating == true)
        {
            SetButtonsInteractable(false);
            transform.DOMove(targetPosition.position, duration).SetEase(Ease.InOutCubic).OnComplete(() => {SetButtonsInteractable(true);});
            isAnimating = false;
        }
    }

    private void SetButtonsInteractable(bool value)
    {
        if (prevButton != null) prevButton.interactable = value;
        if (nextButton != null) nextButton.interactable = value;
        if (selectButton != null) selectButton.interactable = value;
    }
}

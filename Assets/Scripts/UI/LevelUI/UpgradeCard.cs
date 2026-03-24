using UnityEngine;
using UnityEngine.EventSystems;
using DG.Tweening;
using System;

public class UpgradeCard : MonoBehaviour, IPointerClickHandler
{
    private bool flipped = false;
    public Action OnCardClicked;

    private void OnEnable() 
    {
        transform.DOKill();
        transform.localRotation = Quaternion.Euler(0, 180f, 0); 
        transform.localPosition = new Vector3(transform.localPosition.x, transform.localPosition.y, 0f);
        flipped = false;
        
        FlipCard();
    }

public void OnPointerClick(PointerEventData eventData)
{
    Debug.Log("Le clic de souris a physiquement touché la carte !"); // Test inconditionnel

    if (eventData.button == PointerEventData.InputButton.Left && flipped)
    {
        Debug.Log("Clic validé et carte retournée");
        OnCardClicked?.Invoke();
    }
}

    public void FlipCard()
    {

        float targetAngle = flipped ? 180f : 0f;
        
        transform.DORotate(new Vector3(0, targetAngle, 0), 0.25f).SetUpdate(true);
        flipped = !flipped;
    }
}
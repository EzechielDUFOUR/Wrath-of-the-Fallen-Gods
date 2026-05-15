using UnityEngine;
using UnityEngine.EventSystems;
using TMPro;

public class ButtonHoverChevron : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
{
    [SerializeField] private GameObject leftChevron;
    [SerializeField] private GameObject rightChevron;

    private void Start()
    {
        leftChevron.SetActive(false);
        rightChevron.SetActive(false);
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        leftChevron.SetActive(true);
        rightChevron.SetActive(true);
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        leftChevron.SetActive(false);
        rightChevron.SetActive(false);
    }
}

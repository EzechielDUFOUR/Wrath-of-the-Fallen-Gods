using TMPro;
using UnityEngine;

public class InteractionUIManager : MonoBehaviour
{
    [SerializeField] private Transform interactionUI;
    private TextMeshPro interactionText;
    public static InteractionUIManager Instance {get; private set;}

    void Update()
    {
        FaceCamera();
    }

    void Awake()
    {
        if(Instance == null)
            Instance = this;
        else    
            Destroy(gameObject);
    }

    void Start()
    {
        interactionText = interactionUI.GetComponentInChildren<TextMeshPro>();
    }

    public void ShowText(string text, Vector3 worldPosition)
    {
        interactionText.text = text;
        interactionUI.transform.position = worldPosition + Vector3.up * 1.5f;
        interactionUI.gameObject.SetActive(true);
    }

    public void HideText()
    {
        interactionUI.gameObject.SetActive(false);
    }

    public void FaceCamera()
    {
        if(Camera.main != null)
        {
            // LookRotation crée une rotation qui oriente l'objet pour qu'il regarde dans la direction du vecteur entré
            interactionUI.transform.rotation = Quaternion.LookRotation(interactionUI.transform.position - Camera.main.transform.position);
        }
    }
}

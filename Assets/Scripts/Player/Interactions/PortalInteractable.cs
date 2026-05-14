using UnityEngine;

public class PortalInteractable : MonoBehaviour, IInteractable, IInteractionPromptAnchor
{
    private bool isTriggered = false;
    [SerializeField] private float fallbackHeight = 1f;
    [SerializeField] private Transform promptAnchor;

    public void Interact()
    {
        if (CanInteract())
        {
            if (QuestManager.Instance != null) QuestManager.Instance.OnBossPortalInteracted();
            TriggerPortal();
            isTriggered = true;
        }
    }

    public bool CanInteract()
    {
        return !isTriggered;
    }

    public void TriggerPortal()
    {
        // ...
        Debug.Log("Portal Activated");
    }

    public Vector3 GetPromptWorldPosition(Transform viewerCamera)
    {
        if (promptAnchor != null)
            return promptAnchor.position;
        else
            return transform.position + Vector3.up * fallbackHeight;
    }
}
using UnityEngine;

public class PlayerInteraction : MonoBehaviour
{
    public Transform mainCamera;
    public LayerMask interactableMask;
    [SerializeField] private float interactRange;
    private IInteractable currentInteractable;
    private float maxInteractAngle = 70;
    void Update()
    {
        // On regarde en permanence si le joueur regarde un objet interactable
        // Pour cela, on lance un raycast depuis la position de la caméra jusqu'à ce qu'on trouve un objet.

        DetectInteractable();
        if(currentInteractable != null && Input.GetKeyDown(KeyCode.E))
        {
            currentInteractable.Interact();
        }
   }

    private void DetectInteractable()
    {
        Collider[] hits = Physics.OverlapSphere(transform.position, interactRange, interactableMask);
        currentInteractable = GetNearestInteractable(hits);
        if(currentInteractable != null)
        {
            MonoBehaviour currentInteractableMb = currentInteractable as MonoBehaviour;
            if(currentInteractableMb != null)
            {
                Vector3 interactablePosition = currentInteractableMb.transform.position;
                InteractionUIManager.Instance.ShowText("E" ,interactablePosition);
            }
            else
            {
                InteractionUIManager.Instance.HideText();
            }
        }
        else
        {
            InteractionUIManager.Instance.HideText();
        }
        
    }

    private IInteractable GetNearestInteractable(Collider[] hits)
    {
        IInteractable nearest = null;
        float minDistSqr = float.MaxValue;
        Vector3 lookDirection = mainCamera.forward;

        foreach(var hit in hits)
        {
            IInteractable interactable = hit.GetComponentInParent<IInteractable>();
            if(interactable != null && IsInInteractAngle(hit.transform.position, lookDirection))
            {
                float distSqr = (transform.position - hit.transform.position).sqrMagnitude;
                if (distSqr < minDistSqr)
                {
                    minDistSqr = distSqr;
                    nearest = interactable;
                }
            }
        }
        return nearest;
    }

    private bool IsInInteractAngle(Vector3 targetPosition, Vector3 lookDirection)
    {
        Vector3 dirInteractable = (targetPosition - transform.position).normalized;
        float angle = Vector3.Angle(lookDirection, dirInteractable);
        return angle < maxInteractAngle;
    }
}

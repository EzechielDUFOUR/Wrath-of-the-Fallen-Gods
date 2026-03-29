using UnityEngine;

public class PlayerInteraction : MonoBehaviour
{
    public Transform mainCamera;
    public LayerMask interactableMask;
    [SerializeField] private float interactRange;
    private IInteractable currentInteractable;
    private MonoBehaviour previousInteractableMb;
    void Start()
    {
        mainCamera = Camera.main.transform;
    }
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
            if(previousInteractableMb != null && previousInteractableMb != currentInteractableMb)
            {
                var prevOutline = previousInteractableMb.GetComponent<Outline>();
                if(prevOutline != null) prevOutline.enabled = false;
            }
            if(currentInteractableMb != null)
            {
                Vector3 interactablePosition = ResolvePromptPosition(currentInteractable);
                InteractionUIManager.Instance.ShowText("e" ,interactablePosition);
                var outline = currentInteractableMb.GetComponent<Outline>();
                if(outline != null) outline.enabled = true; // effet de glow autour de l'objet ciblé
            }
            else
            {
                InteractionUIManager.Instance.HideText();
            }
            previousInteractableMb = currentInteractableMb;
        }
        else
        {
            if (previousInteractableMb != null)
            {
                var prevOutline = previousInteractableMb.GetComponent<Outline>(); 
                if (prevOutline != null) prevOutline.enabled = false; // désactive l'outline
                previousInteractableMb = null;
            }
            InteractionUIManager.Instance.HideText();
        }
        
        
    }

        private Vector3 ResolvePromptPosition(IInteractable interactable)
    {
        if (interactable is IInteractionPromptAnchor anchorProvider)
        {
            return anchorProvider.GetPromptWorldPosition(mainCamera);
        }

        MonoBehaviour mb = interactable as MonoBehaviour;
        if (mb != null)
        {
            return mb.transform.position + Vector3.up;
        }

        return transform.position + Vector3.up;
    }

    // On affiche l'interactable le plus proche dans la range d'interaction
    private IInteractable GetNearestInteractable(Collider[] hits)
    {
        IInteractable nearest = null;
        float minDistSqr = float.MaxValue;
        Vector3 lookDirection = mainCamera.forward;

        foreach(var hit in hits)
        {
            IInteractable interactable = hit.GetComponentInParent<IInteractable>();
            if(interactable != null && interactable.CanInteract())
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
}
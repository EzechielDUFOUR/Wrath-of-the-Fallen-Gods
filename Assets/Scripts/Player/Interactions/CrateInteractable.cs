using UnityEngine;

public class CrateInteractable : MonoBehaviour, IInteractable, IInteractionPromptAnchor
{
    // Le spawner de crate devra instancier dynamiquement crateDropTable, groundMask, lootParent
    
    public DropTable crateDropTable;
    private bool isOpen = false;
    [SerializeField, FromContext] private Transform lootParent;
    [SerializeField, FromContext] private LayerMask groundMask;
    [SerializeField] private Transform promptAnchor;
    [SerializeField] private float fallbackHeight = 1f;

    public void Interact()
    {
        if (CanInteract())
        {
            if (QuestManager.Instance != null) QuestManager.Instance.OnJarInteracted();
            OpenCrate();
            isOpen = true;
        }
    }

    public bool CanInteract() // Si la crate a déjà été ouverte elle n'est plus interactable.
    {
        return !isOpen;
    }

    private void OpenCrate()
    {
        crateDropTable.Roll();
        LootManager.Instance.InstantiateLoot(crateDropTable, lootParent, transform);
        Destroy(gameObject);
    }

    public Vector3 GetPromptWorldPosition(Transform viewerCamera)
    {
        if (promptAnchor != null)
            return promptAnchor.position;
        else
            return transform.position + Vector3.up * fallbackHeight;
    }
}

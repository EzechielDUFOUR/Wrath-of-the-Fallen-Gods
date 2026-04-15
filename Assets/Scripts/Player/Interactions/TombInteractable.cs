using UnityEngine;

public class TombInteractable : MonoBehaviour, IInteractable, IInteractionPromptAnchor
{
    // Le spawner de crate devra instancier dynamiquement crateDropTable, groundMask, lootParent
    
    public DropTable crateDropTable;
    private bool isOpen = false;
    public Transform lootParent;
    public LayerMask groundMask;
    [SerializeField] private Animator _animator;

    public void Interact()
    {
        if (CanInteract())
        {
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
        _animator.SetBool("isOpen", true);
        crateDropTable.Roll();
        LootManager.Instance.InstantiateLoot(crateDropTable, lootParent, transform);
    }

    public Vector3 GetPromptWorldPosition(Transform viewerCamera)
    {
        return transform.position + new Vector3(0,2.5f,0);
    }
}

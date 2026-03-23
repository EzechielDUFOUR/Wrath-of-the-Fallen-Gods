using UnityEngine;

public interface IInteractable // interface = contrat : définit ce qu'un objet doit pouvoir faire
{
    public void Interact();
    public bool CanInteract();
}

public interface IInteractionPromptAnchor
{
    Vector3 GetPromptWorldPosition(Transform viewerCamera);
}

// playerInteraction définit si on peut intéragir avec l'objet de type iinteractable. 
// iinteractable permet de définir les méthodes d'un objet iinteractable.
// cratesInteractable permet de décrire les méthodes exactes de l'objet crate iinteractable.
using UnityEngine;

public class Statue : MonoBehaviour, IInteractable
{
    private bool isActivated = false;

    public void Interact()
    {
        if (CanInteract())
        {
            ActivateStatue();
            isActivated = true;
        }
    }

    public void ActivateStatue()
    {
        StatueManager.Instance.RegisterStatue();
        return;
    }

    public bool CanInteract()
    {
        return !isActivated;
    }
}

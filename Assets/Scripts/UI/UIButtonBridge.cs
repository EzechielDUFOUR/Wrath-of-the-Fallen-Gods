using UnityEngine;
using UnityEngine.UI;

// Utile pour la StateMachine EnableButtonOnExit
public class UIButtonBridge : MonoBehaviour
{
    [SerializeField] private Button targetButton1, targetButton2, targetButton3;

    private int lockCount = 0;

    public void PushLock()
    {
        lockCount++;
        Apply();
    }

    public void PopLock()
    {
        lockCount = Mathf.Max(0, lockCount - 1);
        Apply();
    }

    private void Apply()
    {
        bool interactable = (lockCount == 0);

        if (targetButton1 != null) targetButton1.interactable = interactable;
        if (targetButton2 != null) targetButton2.interactable = interactable;
        if (targetButton3 != null) targetButton3.interactable = interactable;
    }
}
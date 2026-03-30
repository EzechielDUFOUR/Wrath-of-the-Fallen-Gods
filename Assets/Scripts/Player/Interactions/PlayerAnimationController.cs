using UnityEngine;

public class PlayerAnimationController : MonoBehaviour
{
    [SerializeField] private Animator animator;

    public void StartPrayingAnimation()
    {
        // On active le booléen dans l'Animator, ce qui déclenche la transition
        // vers l'état de prière.
        animator.SetTrigger("isPraying");
    }
}

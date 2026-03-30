using UnityEngine;

public class StunStateBehaviour : StateMachineBehaviour
{
    // Cette fonction est appelée par Unity au moment où l'Animator ENTRE dans l'état
    // auquel ce script est attaché (par exemple, l'état "praying").
    override public void OnStateEnter(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
    {
        // On récupère le script PlayerMovement qui se trouve sur le même objet que l'Animator.
        PlayerMovement player = animator.GetComponentInParent<PlayerMovement>();

        // Si on a bien trouvé le script, on appelle sa méthode pour le "stun".
        if (player != null)
        {
            player.SetStun(true);
            Debug.Log("PlayerStunned");
        }
    }

    // Cette fonction est appelée par Unity au moment où l'Animator QUITTE cet état.
    override public void OnStateExit(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
    {
        // On récupère à nouveau le script PlayerMovement.
        PlayerMovement player = animator.GetComponentInParent<PlayerMovement>();
    
        // Si on a bien trouvé le script, on appelle sa méthode pour retirer le "stun".
        if (player != null)
        {
            player.SetStun(false);
        }
    }
}
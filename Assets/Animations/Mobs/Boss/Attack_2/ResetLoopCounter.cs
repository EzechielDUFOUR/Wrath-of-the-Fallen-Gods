using UnityEngine;

public class ResetLoopCounter : StateMachineBehaviour
{
    override public void OnStateExit(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
    {
        animator.SetInteger("loopAmount", 3);
    }
}
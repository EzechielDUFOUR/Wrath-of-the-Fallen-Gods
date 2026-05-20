using UnityEngine;

public class LoopCounter : StateMachineBehaviour
{
    override public void OnStateExit(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
    {
        int remainingLoops = animator.GetInteger("loopAmount");
        
        if (remainingLoops > 0)
        {
            animator.SetInteger("loopAmount", remainingLoops - 1);
        }
    }
}
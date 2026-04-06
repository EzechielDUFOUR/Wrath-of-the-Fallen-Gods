using UnityEngine;

public class EnableButtonOnExit : StateMachineBehaviour
{
    public override void OnStateEnter(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
    {
        var ui = animator.GetComponent<UIButtonBridge>();
        ui?.PushLock();
    }

    public override void OnStateExit(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
    {
        var ui = animator.GetComponent<UIButtonBridge>();
        ui?.PopLock();
    }
}
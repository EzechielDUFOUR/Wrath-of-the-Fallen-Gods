using UnityEngine;
public class DeathStateBehaviour : StateMachineBehaviour
{
    private bool fired = false;

    public override void OnStateUpdate(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
    {
        if (!fired && stateInfo.normalizedTime >= 1f)
        {
            fired = true;
            PlayerHealth.Instance.OnDeathAnimationFinished();
        }
    }
}
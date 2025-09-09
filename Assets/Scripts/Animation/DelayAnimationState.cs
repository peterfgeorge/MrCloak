using MrCloak.Enemies;
using UnityEngine;

namespace MrCloak.Animation
{
    public class DelayAnimationState : StateMachineBehaviour
    {
        private static readonly int CanSwitch = Animator.StringToHash("CanSwitch");

        public override void OnStateEnter(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
        {
            var flashlightGuyScript = animator.GetComponent<FlashlightGuy>();
            flashlightGuyScript.timer = 0;
            animator.SetBool(CanSwitch, false);
        }
    }
}

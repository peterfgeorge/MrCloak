using System.Collections;
using UnityEngine;

namespace MrCloak.Enemies
{
    public class WizardShootDelayState : StateMachineBehaviour
    {
        // OnStateEnter is called when a transition starts and the state machine starts to evaluate this state
        //override public void OnStateEnter(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
        //{
        //    
        //}
        private bool isWaiting = false; // Prevent multiple triggers
        private MonoBehaviour monoBehaviour;

        override public void OnStateUpdate(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
        {
            // Debug.Log("Normalized Time: " + stateInfo.normalizedTime);
            // Check if animation has completed one full cycle (normalizedTime >= 1)
            if (stateInfo.normalizedTime >= 1f && !isWaiting)
            {
                isWaiting = true; // Prevent multiple triggers

                // Get the script that controls movement
                Wizard wizardScript = animator.GetComponent<Wizard>();

                if (wizardScript != null)
                {
                    animator.speed = 0f; // Freeze the character

                    if (monoBehaviour == null)
                        monoBehaviour = animator.GetComponent<MonoBehaviour>();

                    if (monoBehaviour != null)
                        monoBehaviour.StartCoroutine(ResumeAfterDelay(wizardScript, animator, stateInfo));
                }
            }
        }

        private IEnumerator ResumeAfterDelay(Wizard wizardScript, Animator animator, AnimatorStateInfo stateInfo)
        {
            yield return new WaitForSeconds(wizardScript.shootDelay); // Wait for delay
            // Debug.Log("Animator Speed Before: " + animator.speed);
            animator.speed = 1f;
            // Debug.Log("Animator Speed After: " + animator.speed);
            animator.Play(stateInfo.fullPathHash, -1, 0f); // Restart the animation
            isWaiting = false; // Reset for the next loop
        }
    }
}

    // OnStateExit is called when a transition ends and the state machine finishes evaluating this state
    //override public void OnStateExit(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
    //{
    //    
    //}

    // OnStateMove is called right after Animator.OnAnimatorMove()
    //override public void OnStateMove(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
    //{
    //    // Implement code that processes and affects root motion
    //}

    // OnStateIK is called right after Animator.OnAnimatorIK()
    //override public void OnStateIK(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
    //{
    //    // Implement code that sets up animation IK (inverse kinematics)
    //}

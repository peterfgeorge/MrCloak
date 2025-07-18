using UnityEngine;
using UnityEngine.Rendering.Universal;

namespace MrCloak.Light
{
    public class SwitchLightLayer : StateMachineBehaviour
    {
        private Light2D childLight;
        // OnStateEnter is called when a transition starts and the state machine starts to evaluate this state
        override public void OnStateEnter(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
        {
            childLight = animator.gameObject.GetComponentInChildren<Light2D>();

            if (childLight != null)
            {
                childLight.m_ApplyToSortingLayers = new int[] {
                    SortingLayer.NameToID("Default"),
                    SortingLayer.NameToID("Background"),
                    SortingLayer.NameToID("Fog of war"),
                    SortingLayer.NameToID("LightSource"),
                    SortingLayer.NameToID("Enemy"),
                    SortingLayer.NameToID("Flashlight"),
                };
            }
            else
            {
                Debug.LogError("No Light2D found");
            }
        }

        // OnStateUpdate is called on each Update frame between OnStateEnter and OnStateExit callbacks
        //override public void OnStateUpdate(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
        //{
        //    
        //}

        // OnStateExit is called when a transition ends and the state machine finishes evaluating this state
        override public void OnStateExit(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
        {
            childLight = animator.gameObject.GetComponentInChildren<Light2D>();

            if (childLight != null)
            {
                childLight.m_ApplyToSortingLayers = new int[] {
                    SortingLayer.NameToID("Default"),
                    SortingLayer.NameToID("Background"),
                    SortingLayer.NameToID("Fog of war"),
                    SortingLayer.NameToID("LightSource"),
                    SortingLayer.NameToID("Flashlight"),
                };
            }
            else
            {
                Debug.LogError("No Light2D found");
            }
        }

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
    }
}

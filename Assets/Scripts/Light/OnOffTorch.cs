using System.Collections;
using UnityEngine;

namespace MrCloak.Light
{
    public class OnOffTorch : MonoBehaviour
    {
        public enum TorchTrigger
        {
            TimeBased,
            Button,
            TimeAndButton
        }
        public TorchTrigger torchTrigger = TorchTrigger.TimeBased;
        public float initDelay = 0;
        private bool delayOver = true;
        public float onDuration = 1;
        public float offDuration = 1;
        private float timer = 0;
        private bool isOn = true;
        private bool onButton = false;
        private LightDetection lightDetection;

        private Animator animator;
        // Start is called once before the first execution of Update after the MonoBehaviour is created
        void Start()
        {
            animator = GetComponent<Animator>();
            lightDetection = GetComponent<LightDetection>();
            lightDetection.enabled = true;
            FreezeTorchAnim();
            StartCoroutine(UnfreezeAfterDelay());
        }

        // Update is called once per frame
        void Update()
        {
            if (torchTrigger == TorchTrigger.Button || (onButton && torchTrigger == TorchTrigger.TimeAndButton)) return;
            
            if (delayOver)
            {
                timer += Time.deltaTime;
            }

            if (isOn)
            {
                if (timer >= onDuration)
                {
                    animator.SetBool("isOn", false);
                    isOn = false;
                    timer = 0;
                    lightDetection.enabled = false;
                    // Debug.Log("Torch is off");
                }
            }
            else
            {
                if (timer >= offDuration)
                { 
                    animator.SetBool("isOn", true);
                    isOn = true;
                    timer = 0;
                    // Debug.Log("Torch is on");
                }
            }
        }

        void FreezeTorchAnim()
        {
            delayOver = false;

            if (animator != null)
            {
                animator.speed = 0; // Stops animation playback
            }
        }

        IEnumerator UnfreezeAfterDelay()
        {
            yield return new WaitForSeconds(initDelay);

            if (animator != null)
            {
                animator.speed = 1;
            }

            delayOver = true;
        }

        public void EnableScript()
        {
            if (lightDetection != null) lightDetection.enabled = true;
        }

        public void TurnOffLight()
        {
            animator.SetBool("isOn", false);
            isOn = false;
            timer = 0;
            lightDetection.enabled = false;
            onButton = true;
        }

        public void TurnOnLight()
        {
            Debug.Log("ayoooo");
            animator.SetBool("isOn", true);
            isOn = true;
            timer = 0;
            onButton = false;
        }
    }
}

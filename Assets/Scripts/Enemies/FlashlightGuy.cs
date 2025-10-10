using System.Collections.Generic;
using FMODUnity;
using Pathfinding;
using UnityEngine;

namespace MrCloak.Enemies
{
    public class FlashlightGuy : MonoBehaviour
    {
        public Animator animator;
        public float speed;

        public float startWaitTime;
        private float waitTime;

        private List<Vector3> moveSpots = new List<Vector3>(); // Stores world positions of waypoints
        private List<float> waitTimes = new List<float>();
        private int currentSpot = 0;

        private Vector3 movement;
        private Vector3 previousPosition;
        private IAstarAI parentAi;
        private AIDestinationSetter parentTarget;
        private GameObject tempTarget;
    
        public bool doLoop = true;
        private bool goingBack = false;
        private bool reachedSpot = true;
    
        public float timer = 0;
        public EventReference footsteps;
        public float footstepTimer = 0.3f;
        private bool yFlip = false;
        private float _footstepTimer;


        private void Awake() {
            tempTarget = new GameObject("TempTarget");
        }
    
        void Start()
        {
            animator.SetBool("CanSwitch", true);
            // Find all waypoints under the "Waypoints" child
            Transform waypointsParent = transform.Find("Waypoints");
            if (waypointsParent != null)
            {
                foreach (Transform child in waypointsParent)
                {
                    moveSpots.Add(child.position); // Store world position instead of reference

                    if (child.GetComponent<Waypoint>() != null)
                    {
                        waitTimes.Add(child.GetComponent<Waypoint>().waitTime);
                    }
                    else
                    {
                        waitTimes.Add(waitTime);
                    }
                }
            }

            if (moveSpots.Count == 0)
            {
                Debug.LogError("No waypoints assigned for " + gameObject.name);
            }

            parentAi = GetComponentInParent<IAstarAI>();
            parentTarget = GetComponentInParent<AIDestinationSetter>();
            previousPosition = transform.position;
            waitTime = startWaitTime;
        }

        void FixedUpdate() {
            // Only move if wait time is over and parent has reached the target
            if (waitTime <= 0 || !reachedSpot)
            {
                // Debug.Log("Moving");
                reachedSpot = false;
                Vector3 targetPosition = moveSpots[currentSpot];
                waitTime = waitTimes[currentSpot];
                tempTarget.transform.position = targetPosition;
                parentTarget.target = tempTarget.transform;

                // Check if the character reached the current spot
                if (Vector3.Distance(tempTarget.transform.position, parentTarget.transform.position) < 0.2f)
                {
                    reachedSpot = true;
                    // Debug.Log("Reached spot: " + currentSpot);
                    if(doLoop) {
                        // Debug.Log("Reached spot");
                        // Debug.Log("Current spot: " + currentSpot);
                        // Debug.Log("Length: " + moveSpots.Count);
                        // currentSpot = (currentSpot + 1) % moveSpots.Count;
                    } else {
                        if(!goingBack) {
                            currentSpot++;
                        } else {
                            currentSpot--;
                        }
                        if(currentSpot >= moveSpots.Count) {
                            // Debug.Log("Current spot: " + currentSpot);
                            // Debug.Log("Length: " + moveSpots.Count);
                            goingBack = true;
                            currentSpot = moveSpots.Count - 2;
                        } else if(currentSpot < 0) {
                            goingBack = false;
                            currentSpot = 1;
                        }
                    }
                }
            }
            else if (reachedSpot && waitTime > 0)
            {
                // If waiting, set movement to zero
                movement = Vector2.zero;
                waitTime -= Time.deltaTime;
                // Debug.Log("Waiting");
            }

            previousPosition = transform.position;
        }

        void Update()
        {
            Vector2 parentVelocity = parentAi.velocity; // Get parent's velocity

            timer += Time.deltaTime;
            if(timer > .1f) {
                //animator.SetBool("CanSwitch", true);
            } else {
                //animator.SetBool("CanSwitch", false);
            }

            if(Mathf.Abs(parentVelocity.x) < Mathf.Abs(parentVelocity.y)) {
                // we need to have a timer that counts up from 0 to .2 and when this is true we can set the animator bool to actually switch the animation
                // however, this check is running every update when I only want this check to run when the animation is actually switching
                // so what I can do is check if the animator bool is true and only check then if x is less than y and if so, set the timer to 0 and add time to the timer until it reaches .2
                // then set the animator bool to false and the animation will switch
            
                animator.SetBool("XGreater", false);
            } else if(Mathf.Abs(parentVelocity.x) > .8f) {
                animator.SetBool("XGreater", true);
            }
        
            animator.SetFloat("XSpeed", Mathf.Abs(parentVelocity.x)); 
            animator.SetFloat("YSpeed", parentVelocity.y);
        
            if (_footstepTimer > 0f)
                _footstepTimer -= Time.deltaTime;
            if (parentVelocity.sqrMagnitude > 0.1f && _footstepTimer <= 0f)
            {
                _footstepTimer = footstepTimer;
                RuntimeManager.PlayOneShot(footsteps, transform.position);
            }

            float velocityX = parentAi.velocity.x;
            if (velocityX < -0.6  && transform.eulerAngles.y != 180f && yFlip == false)
            {
                timer = 0;
                yFlip = true;
                //animator.SetBool("CanSwitch", false);
            }
            else if (velocityX > 0.6  && transform.eulerAngles.y != 0f && yFlip == false)
            {
                timer = 0;
                yFlip = true;
                //animator.SetBool("CanSwitch", false);
            }

            if (velocityX < -0.6  && transform.eulerAngles.y != 180f)
            {
                transform.eulerAngles = new Vector3(0, 180, 0);
                yFlip = false;
            }
            else if (velocityX > 0.6  && transform.eulerAngles.y != 0f)
            {
                transform.eulerAngles = Vector3.zero;
                yFlip = false;
            }
        }
    }
}

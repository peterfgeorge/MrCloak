using UnityEngine;
using Pathfinding;
using System.Collections.Generic;

public class FlashlightGuy : MonoBehaviour
{
    public Animator animator;
    public float speed;

    public float startWaitTime;
    private float waitTime;

    private List<Vector3> moveSpots = new List<Vector3>(); // Stores world positions of waypoints
    private int currentSpot = 0;

    private Vector3 movement;
    private Vector3 previousPosition;
    private IAstarAI parentAi;
    private AIDestinationSetter parentTarget;
    private GameObject tempTarget;
    
    public bool doLoop = true;
    private bool goingBack = false;
    private bool reachedSpot = true;


    private void Awake() {
        tempTarget = new GameObject("TempTarget");
    }
    
    void Start()
    {
        // Find all waypoints under the "Waypoints" child
        Transform waypointsParent = transform.Find("Waypoints");
        if (waypointsParent != null)
        {
            foreach (Transform child in waypointsParent)
            {
                moveSpots.Add(child.position); // Store world position instead of reference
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
            Debug.Log("Moving");
            reachedSpot = false;
            Vector3 targetPosition = moveSpots[currentSpot];
            tempTarget.transform.position = targetPosition;
            parentTarget.target = tempTarget.transform;

            // Check if the character reached the current spot
            if (Vector3.Distance(tempTarget.transform.position, parentTarget.transform.position) < 0.2f)
            {
                reachedSpot = true;
                Debug.Log("Reached spot");
                if(doLoop) {
                    currentSpot = (currentSpot + 1) % moveSpots.Count;
                } else {
                    if(!goingBack) {
                        currentSpot++;
                    } else {
                        currentSpot--;
                    }
                    if(currentSpot >= moveSpots.Count) {
                        Debug.Log("Current spot: " + currentSpot);
                        Debug.Log("Length: " + moveSpots.Count);
                        goingBack = true;
                        currentSpot = moveSpots.Count - 2;
                    } else if(currentSpot < 0) {
                        goingBack = false;
                        currentSpot = 1;
                    }
                }
                
                if(moveSpots[currentSpot].x > transform.position.x) {
                    transform.eulerAngles = new Vector3(0, 180, 0);
                } else {
                    transform.eulerAngles = Vector3.zero;
                }
                waitTime = startWaitTime; // Reset the wait time
            }
        }
        else if (reachedSpot && waitTime > 0)
        {
            // If waiting, set movement to zero
            movement = Vector2.zero;
            waitTime -= Time.deltaTime;
            Debug.Log("Waiting");
        }

        previousPosition = transform.position;
    }

    void Update()
    {
        Vector2 parentVelocity = parentAi.velocity; // Get parent's velocity
        animator.SetFloat("XSpeed", Mathf.Abs(parentVelocity.x)); 
        animator.SetFloat("YSpeed", parentVelocity.y);

        float velocityX = parentAi.velocity.x;
        if (velocityX < -0.1)
        {
            transform.eulerAngles = new Vector3(0, 180, 0);
        }
        else if (velocityX > 0.1)
        {
            transform.eulerAngles = Vector3.zero;
        }
    }
}

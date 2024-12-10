using UnityEngine;

public class FlashlightGuy : MonoBehaviour
{
    public Animator animator;
    public float speed;

    public float startWaitTime;
    private float waitTime;

    public Transform[] moveSpots;
    private int currentSpot = 0;

    private Vector2 movement;
    private Vector2 previousPosition;
    
    void Start()
    {
        previousPosition = transform.position;
    }

    void FixedUpdate() {
        // Only move if wait time is over
        if (waitTime <= 0)
        {
            Vector2 targetPosition = moveSpots[currentSpot].position;
            Vector2 newPosition = Vector2.MoveTowards(transform.position, targetPosition, speed * Time.deltaTime);

            // Calculate the movement vector
            movement = (newPosition - (Vector2)transform.position) / Time.deltaTime;

            // Update the position
            transform.position = newPosition;

            // Check if the character reached the current spot
            if (Vector2.Distance(transform.position, moveSpots[currentSpot].position) < 0.2f)
            {
                currentSpot = (currentSpot + 1) % moveSpots.Length;
                if(moveSpots[currentSpot].position.x > transform.position.x) {
                    transform.eulerAngles = new Vector3(0, 180, 0);
                } else {
                    transform.eulerAngles = Vector3.zero;
                }
                waitTime = startWaitTime; // Reset the wait time
            }
        }
        else
        {
            // If waiting, set movement to zero
            movement = Vector2.zero;
            waitTime -= Time.deltaTime;
        }

        previousPosition = transform.position;
    }

    void Update()
    {
        
        animator.SetFloat("XSpeed", Mathf.Abs(movement.x));
        animator.SetFloat("YSpeed", Mathf.Abs(movement.y));

        // Flip the sprite based on movement direction
        if (movement.x < 0)
        {
            transform.eulerAngles = new Vector3(0, 180, 0);
        }
        else if (movement.x > 0)
        {
            transform.eulerAngles = Vector3.zero;
        }
    }
}

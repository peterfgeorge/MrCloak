using UnityEngine;

public class Spider : MonoBehaviour
{
    private enum SpiderState { Idle, Chasing, Returning, Attacking, Eating }
    private SpiderState currentState = SpiderState.Idle;

    [Header("References")]
    [SerializeField] private Transform target;
    [SerializeField] private Transform home;

    [Header("Settings")]
    [SerializeField] private float chaseRange = 5f;
    [SerializeField] private float attackRange = 1f;
    [SerializeField] private LayerMask targetLayer;


    private Rigidbody2D rb;
    private Animator animator;
    private PolygonCollider2D polyCollider;
    GameObject player;
    GameObject playerFeet;
    Vector2 origin;
    Vector2 direction;
    RaycastHit2D hit;
    private bool playerInSight;

    // Or remove the Raycast if not needed:



    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        animator = GetComponentInChildren<Animator>();
        polyCollider = GetComponentInChildren<PolygonCollider2D>();
    }
    private void Start()
    {
        player = GameObject.Find("Player");
        playerFeet = GameObject.Find("Player/Feet pos");
        Debug.DrawRay(origin, direction * 10, Color.red, 100f);
    }

    private void Update()
    {
        switch (currentState)
        {
            case SpiderState.Idle:
                Idle();
                break;
            case SpiderState.Chasing:
                Chasing();
                break;
            case SpiderState.Returning:
                Returning();
                break;
            case SpiderState.Attacking:
                Attacking();
                break;
            case SpiderState.Eating:
                Eating();
                break;
        }

        AnimConditionsUpdate();
        RaycastTrigger();
    }

    private void Idle()
    {
        // Look for target in range
        //if (Vector3.Distance(transform.position, target.position) < chaseRange)
        // ChangeState(SpiderState.Chasing);
    }

    private void Chasing()
    {
        // Move toward target
        // transform.position = Vector3.MoveTowards(transform.position, target.position, 3f * Time.deltaTime);

        // float distance = Vector3.Distance(transform.position, target.position);

        // if (distance <= attackRange)
        // {
        //     ChangeState(SpiderState.Attacking);
        // }
        // else if (distance > chaseRange * 2f) // lost target
        // {
        //     ChangeState(SpiderState.Returning);
        // }
    }

    private void Returning()
    {
        // Go back home
        transform.position = Vector3.MoveTowards(transform.position, home.position, 3f * Time.deltaTime);

        if (Vector3.Distance(transform.position, home.position) < 0.1f)
            ChangeState(SpiderState.Idle);
    }

    private void Attacking()
    {
        // Play attack animation, then go to eating
        Debug.Log("Spider attacks!");
        ChangeState(SpiderState.Eating);
    }

    private void Eating()
    {
        // Play eating animation, restore health, etc.
        Debug.Log("Spider eats...");
        // After eating, return home
        ChangeState(SpiderState.Returning);
    }

    private void ChangeState(SpiderState newState)
    {
        currentState = newState;
        // You could also trigger animation here if needed
    }

    private void AnimConditionsUpdate()
    {
        Debug.Log("linear velocity " + rb.linearVelocityX);
        float xSpeed = rb.linearVelocityX;
        float ySpeed = rb.linearVelocityY;

        animator.SetFloat("XSpeed", rb.linearVelocityX);
        animator.SetFloat("YSpeed", rb.linearVelocityY);

        if (xSpeed > ySpeed)
        {
            animator.SetBool("XGreater", true);
        }
        else
        {
            animator.SetBool("XGreater", false);
        }
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            playerInSight = true;
        }
    }
    void OnTriggerExit2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            playerInSight = false;
        }
    }
    private void RaycastTrigger()
    {
        if (!playerInSight) return;

        Debug.Log("RaycastTrigger");

        origin = transform.position;
        direction = (playerFeet.transform.position - transform.position).normalized;
        hit = Physics2D.Raycast(origin, direction, Mathf.Infinity, targetLayer);


        if (hit.collider != null)
        {
            Debug.Log("Hit " + hit.collider.name);
            if (hit.collider.CompareTag("Player"))
            {
                Debug.DrawRay(origin, direction * 10, Color.red);
                if (currentState == SpiderState.Idle)
                    ChangeState(SpiderState.Chasing);
                Debug.Log("Player Spotted!");
            }
            else
            {
                Debug.DrawRay(origin, direction * 10, Color.yellow);
                Debug.Log("Player not in sight");
            }
        }
        else
        {
            Debug.DrawRay(origin, direction * 10, Color.green);
            Debug.Log("Nothing hit");
        }
    }
}

using UnityEngine;
using Pathfinding;
using System;

public class Spider : MonoBehaviour
{
    private enum SpiderState { Idle, Chasing, Returning, Attacking, Eating }
    public enum IdleStartState { Front, Back, Left, Right }

    private SpiderState currentState = SpiderState.Idle;

    [Header("References")]
    [SerializeField] private Transform target;

    [Header("Settings")]
    [SerializeField] private float chaseRange = 5f;
    [SerializeField] private float attackRange = 3f;
    [SerializeField] private float eatRange = .3f;
    [SerializeField] private LayerMask targetLayer;
    [SerializeField] private IdleStartState idleStartState = IdleStartState.Front;


    private Rigidbody2D rb;
    private Animator animator;
    private PolygonCollider2D polyCollider;
    GameObject player;
    GameObject playerFeet;
    Vector2 origin;
    Vector2 direction;
    RaycastHit2D hit;
    private bool targetInSight;
    private GameObject spiderTarget;
    private IAstarAI spiderAi;
    private Seeker seeker;
    private AIDestinationSetter aITarget;
    private Vector2 velocity;
    public float chaseSpeed = 5.5f;
    public float attackSpeed = 10f;
    private Vector2 home;
    private AnimatorClipInfo[] startIdleAnim;
    string startAnimName;
    private bool flippedAtStart = false;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        animator = GetComponentInChildren<Animator>();
        polyCollider = GetComponentInChildren<PolygonCollider2D>();
        spiderAi = GetComponent<IAstarAI>();
        seeker = GetComponent<Seeker>();
        aITarget = GetComponent<AIDestinationSetter>();
    }
    private void Start()
    {
        player = GameObject.Find("Player");
        playerFeet = GameObject.Find("Player/Feet pos");
        home = transform.position;

        if (idleStartState == IdleStartState.Front)
        {
            animator.Play("SpiderIdleFront");
            startAnimName = "SpiderIdleFront";
        }
        else if (idleStartState == IdleStartState.Back)
        {
            animator.Play("SpiderIdleBack");
            startAnimName = "SpiderIdleBack";
        }
        else if (idleStartState == IdleStartState.Left)
        {
            animator.Play("SpiderIdleSide");
            startAnimName = "SpiderIdleSide";
            transform.eulerAngles = Vector3.zero;
        }
        else if (idleStartState == IdleStartState.Right)
        {
            animator.Play("SpiderIdleSide");
            startAnimName = "SpiderIdleSide";
            transform.eulerAngles = new Vector3(0, 180, 0);
            flippedAtStart = true;
        }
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
        Debug.Log("Chasing");

        if (Vector3.Distance(spiderTarget.transform.position, transform.position) < attackRange)
        {
            animator.SetBool("Attacking", true);
            spiderAi.maxSpeed = attackSpeed;
            ChangeState(SpiderState.Attacking);
            return;
        }
        else if (Vector3.Distance(spiderTarget.transform.position, transform.position) > chaseRange)
        {
            spiderAi.destination = home;
            spiderAi.maxSpeed = 3f;
            ChangeState(SpiderState.Returning);
            return;
        }
    }

    private void Returning()
    {
        // Go back home
        transform.position = Vector3.MoveTowards(transform.position, home, 3f * Time.deltaTime);

        if (Vector3.Distance(transform.position, home) < 0.1f)
        {
            aITarget.target = null;
            spiderAi.destination = transform.position;
            spiderAi.maxSpeed = 0;
            spiderAi.canMove = false;
            
            animator.SetFloat("XSpeed", 0);
            animator.SetFloat("YSpeed", 0);
            animator.Play(startAnimName);

            if (flippedAtStart)
                transform.eulerAngles = new Vector3(0, 180, 0);
            else
                transform.eulerAngles = Vector3.zero;

            ChangeState(SpiderState.Idle);
        }
    }

    private void Attacking()
    {
        // Play attack animation, then go to eating
        Debug.Log("Spider attacks!");
        if (Vector3.Distance(spiderTarget.transform.position, transform.position) < eatRange)
        {
            if (!spiderTarget.CompareTag("Player"))
            {
                Destroy(spiderTarget);
            }
            animator.SetBool("Attacking", false);
            ChangeState(SpiderState.Eating);
            return;
        }
    }

    private void Eating()
    {
        // Play eating animation, restore health, etc.
        Debug.Log("Spider eats...");
        
    }

    private void ChangeState(SpiderState newState)
    {
        currentState = newState;
        // You could also trigger animation here if needed
    }

    private void AnimConditionsUpdate()
    {
        if (currentState == SpiderState.Idle) return;

        velocity = spiderAi.velocity;
        float xSpeed = velocity.x;
        float ySpeed = velocity.y;

        animator.SetFloat("XSpeed", Mathf.Abs(xSpeed));
        animator.SetFloat("YSpeed", ySpeed);

        if (Math.Abs(xSpeed) > Math.Abs(ySpeed))
        {
            animator.SetBool("XGreater", true);
        }
        else
        {
            animator.SetBool("XGreater", false);
        }

        if (xSpeed < -0.4f)
        {
            transform.eulerAngles = Vector3.zero;
        }
        else if (xSpeed > 0.4f)
        {
            transform.eulerAngles = new Vector3(0, 180, 0);
        }
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        Debug.Log("Trigger entered by " + other.name);
        if ((other.CompareTag("Player") || other.CompareTag("Enemy")) && (currentState != SpiderState.Attacking && currentState != SpiderState.Eating))
        {
            spiderTarget = other.gameObject;
            aITarget.target = spiderTarget.transform;
            targetInSight = true;
        }
    }
    void OnTriggerExit2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            targetInSight = false;
        }
    }
    private void RaycastTrigger()
    {
        if (!targetInSight) return;

        Debug.Log("RaycastTrigger");

        origin = transform.position;
        direction = (spiderTarget.transform.position - transform.position).normalized;
        hit = Physics2D.Raycast(origin, direction, Mathf.Infinity, targetLayer);


        if (hit.collider != null)
        {
            Debug.Log("Hit " + hit.collider.name);
            if (hit.collider.CompareTag("Player") || hit.collider.CompareTag("Enemy"))
            {
                Debug.DrawRay(origin, direction * 10, Color.red);
                if (currentState == SpiderState.Idle)
                {
                    spiderAi.maxSpeed = chaseSpeed;
                    spiderAi.canMove = true;
                    aITarget.target = spiderTarget.transform;
                    ChangeState(SpiderState.Chasing);
                }
                Debug.Log("Target Spotted!");
            }
            else
            {
                Debug.DrawRay(origin, direction * 10, Color.yellow);
                Debug.Log("Target not in sight");
            }
        }
        else
        {
            Debug.DrawRay(origin, direction * 10, Color.green);
            Debug.Log("Nothing hit");
        }
    }
}

using System;
using UnityEngine;
using System.Collections.Generic;
using System.Collections;
using UnityEngine.AI;
using Pathfinding;

public class LargeHenchman : MonoBehaviour
{
    public static List<LargeHenchman> Henchmen = new();
    private Transform target;
    public bool chasing = false;
    public Animator animator;
    public List<GameObject> lights;
    private bool hasFlipped = false;

    private Vector3 startingPosition;
    public PolygonCollider2D chaseArea;

    private IAstarAI parentAi;
    private AIDestinationSetter parentTarget;
    private float waitTimer = 0;
    private bool waiting = false;
    private GameObject tempTarget;

    private void Awake() {
        target = GameObject.FindWithTag("Player").transform;
        // Debug.Log(target);
        startingPosition = transform.parent.position;
        tempTarget = new GameObject("TempTarget");
    }

    void Start() {
        parentAi = GetComponentInParent<IAstarAI>();
        parentTarget = GetComponentInParent<AIDestinationSetter>();

        if (parentAi == null)
        {
            Debug.LogError("ParentAi not found on parent GameObject!");
        }
    }

    private void OnEnable()
    {
        Henchmen.Add(this);
    }

    private void OnDisable()
    {
        Henchmen.Remove(this);
    }

    // Update is called once per frame
    void Update()
    {
        float velocityX = parentAi.velocity.x;

        if (target && chasing) {
            animator.SetBool("IsChasing", true);
            parentAi.canMove = true;
        }            

        if (velocityX < -0.4f) {
            transform.eulerAngles = new Vector3(0, 180, 0);
            
        } else if (velocityX > 0.4f) {
                transform.eulerAngles = Vector3.zero;
        }
        if(waiting) {
            waitTimer += Time.deltaTime;
            if(waitTimer > 3) {
                returnToOriginalPosition();
            }
        }
        if(Vector3.Distance(transform.parent.position, startingPosition) > .3f && !chasing && !waiting) {
            // Debug.Log(transform.parent.position + " " + startingPosition);
            henchmanWait();
            animator.SetBool("IsChasing", false);
            parentAi.canMove = false;
        } else if (Vector3.Distance(transform.parent.position, startingPosition) < .3f && !chasing) {
            // Debug.Log(transform.parent.position + " " + startingPosition);
            animator.SetBool("IsChasing", false);
            parentAi.canMove = false;
        }
    }

    public void OnTriggerEnter2D(Collider2D collision)
    {
        if (!collision.gameObject.CompareTag("Player")) return;
        waiting = false;
        waitTimer = 0;
        chasing = true;
        animator.SetBool("IsChasing", true);
        parentTarget.target = target;
    }
    void OnCollisionEnter2D(Collision2D collision) {
        Debug.Log("collided!");
    }
    void OnTriggerExit2D(Collider2D collision)
    {
        Debug.Log("No longer chasing");
        if (collision.gameObject == chaseArea.gameObject) {
            henchmanWait();
        }
    }

    void henchmanWait() {
        Debug.Log("Henchman waiting");
        chasing = false;
        parentAi.canMove = false;
        animator.SetBool("IsChasing", false);
        waiting = true;
    }

    void returnToOriginalPosition() {
        Debug.Log("Returning to original position");
        tempTarget.transform.position = startingPosition;
        parentTarget.target = tempTarget.transform;
        parentAi.canMove = true;
        animator.SetBool("IsChasing", true);
    }
}

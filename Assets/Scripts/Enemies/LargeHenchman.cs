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

    private Vector2 startingPosition;
    public PolygonCollider2D chaseArea;

    private IAstarAI parentAi;

    private void Awake() {
        target = GameObject.FindWithTag("Player").transform;
        Debug.Log(target);
        startingPosition = transform.position;
    }

    void Start() {
        parentAi = GetComponentInParent<IAstarAI>();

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

        // if (velocityX < -0.4f) {
        //     transform.parent.eulerAngles = new Vector3(0, 180, 0);
        //     if (!hasFlipped) {
        //         // Move only on the x-axis by -0.5
        //         transform.parent.position = new Vector3(transform.parent.position.x - 1.75f, transform.parent.position.y, transform.parent.position.z);
        //         hasFlipped = true;
        //         Debug.Log("Flipped Left");
        //     }
        // } else if (velocityX > 0.4f) {
        //         transform.parent.eulerAngles = Vector3.zero;
        //         if (hasFlipped) {
        //             // Move only on the x-axis by 0.5
        //             transform.parent.position = new Vector3(transform.parent.position.x + 1.75f, transform.parent.position.y, transform.parent.position.z);
        //             hasFlipped = false;
        //             Debug.Log("Flipped Right");
        //         }
        // }
    }

    void OnTriggerEnter2D(Collider2D collision)
    {
        if (!collision.gameObject.CompareTag("Player")) return;
        chasing = true;
        animator.SetBool("IsChasing", true);
    }
    void OnCollisionEnter2D(Collision2D collision) {
        Debug.Log("collided!");
    }
    void OnTriggerExit2D(Collider2D collision)
    { Debug.Log("No longer chasing");
        if (collision.gameObject == chaseArea.gameObject) {
            chasing = false;
            parentAi.canMove = false;
            animator.SetBool("IsChasing", false);
        }
    }
}

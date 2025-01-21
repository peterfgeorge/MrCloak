using System;
using UnityEngine;
using System.Collections.Generic;
using UnityEngine.AI;

public class LargeHenchman : MonoBehaviour
{
    public static List<LargeHenchman> Henchmen = new();
    public float moveSpeed = 5f;
    Rigidbody2D rb;
    private Transform target;
    Vector2 moveDirection;
    public bool chasing = false;
    public Animator animator;
    public List<GameObject> lights;

    public NavMeshAgent agent;

    private void Awake() {
        rb = GetComponent<Rigidbody2D>();
        target = GameObject.FindWithTag("Player").transform;
        Debug.Log(target);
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
        if (target && chasing) {
            animator.SetBool("IsChasing", true);
            // Vector3 direction = (target.position - transform.position).normalized;
            // moveDirection = direction;

            agent.SetDestination(target.position);
        }
    }

    private void FixedUpdate() {
        // if (target && chasing) {
        //     rb.linearVelocity = new Vector2(moveDirection.x, moveDirection.y) * moveSpeed;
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
}

using System;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerController : MonoBehaviour
{
    public float moveSpeed = 5f;
    public float rollSpeed = 8f;
    public InputActionReference movementInput;
    public InputActionReference rollInput;

    private Rigidbody2D rb;
    private Vector2 movement;
    private bool isRolling;
    private float rollCooldown = 3f;

    public Animator animator;
    private SpriteRenderer spriteRenderer;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        spriteRenderer = GetComponent<SpriteRenderer>();

        rollInput.action.performed += context => StartRoll();
    }

    void Update()
    {
        rollCooldown += Time.deltaTime;
        Debug.Log(rollCooldown);

        if (!isRolling)
        {
            movement = movementInput.action.ReadValue<Vector2>();
            

            animator.SetFloat("XSpeed", Mathf.Abs(movement.x * moveSpeed));
            animator.SetFloat("YSpeed", Mathf.Abs(movement.y * moveSpeed));

            if (movement.x < 0)
                transform.eulerAngles = new Vector3(0, 180, 0);
            else
                transform.eulerAngles = Vector3.zero;
        }
    }

    void FixedUpdate()
    {
        if (!isRolling)
        {
            rb.MovePosition(rb.position + movement * moveSpeed * Time.fixedDeltaTime);
        } else {
            rb.MovePosition(rb.position + movement * rollSpeed * Time.fixedDeltaTime);
        }
    }

    private void StartRoll()
    {
        Debug.Log("Rolling");
        if (!isRolling && rollCooldown >= 1.5f && (Math.Abs(movement.x) > .1f || Math.Abs(movement.y) > .1))
        {
            
            isRolling = true;
            animator.SetBool("IsRolling", true);
        }
    }

    public void EndRoll() // Called by animation event
    {
        isRolling = false;
        animator.SetBool("IsRolling", false);
        rollCooldown = 0;
    }
}

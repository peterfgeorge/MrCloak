using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerController : MonoBehaviour
{
    public float moveSpeed = 5f;

    public InputActionReference movementInput;
    
    private Rigidbody2D rb;
    private Vector2 movement;

    public Animator animator;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    void Update()
    {
        float moveX = Input.GetAxisRaw("Horizontal");
        float moveY = Input.GetAxisRaw("Vertical");

        // movement = new Vector2(moveX, moveY).normalized;
        movement = movementInput.action.ReadValue<Vector2>();
        
        if(movement.sqrMagnitude > 0.01f)
            animator.Play("playerRunning");
        else
            animator.Play("playerIdle");
    }

    void FixedUpdate()
    {
        rb.MovePosition(rb.position + movement * moveSpeed * Time.fixedDeltaTime);
    }
}

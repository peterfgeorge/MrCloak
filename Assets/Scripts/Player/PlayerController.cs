using System;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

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

    public Transform feetPos;
    public CapsuleCollider2D playerCollider;
    public LayerMask whatIsLight;
    public LayerMask whatIsDeathLight;
    private bool inLight;
    private bool inDeathLight;
    public float checkRadius;
    private float lightTimer = 0;
    private float deathLightTimer = 0;
    private Collider2D currentLightCollider;
    private GameObject currentLight;

    public bool foundKey = false;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        spriteRenderer = GetComponent<SpriteRenderer>();

        rollInput.action.performed += context => StartRoll();
    }

    void Update()
    {
        currentLightCollider = Physics2D.OverlapCircle(feetPos.position, checkRadius, whatIsLight);
        inLight = Physics2D.OverlapCircle(feetPos.position, checkRadius, whatIsLight);
        inDeathLight = Physics2D.OverlapBox(playerCollider.bounds.center, playerCollider.bounds.size, 0f, whatIsDeathLight);

        if(inLight) {
            currentLight = currentLightCollider.gameObject;
            lightTimer += Time.deltaTime;
            Debug.Log(lightTimer);
            if(lightTimer > 1.5f) {
                Debug.Log("ENEMIES ARE NOW CHASING YOU!!!");
                henchmenChase(currentLight);
            }
        } else if(inDeathLight) {
            deathLightTimer += Time.deltaTime;
            Debug.Log(lightTimer);
            if(deathLightTimer > 0.1f) {
                SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
            }
        } else {
            lightTimer = 0;
        }

        rollCooldown += Time.deltaTime;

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

    void OnCollisionEnter2D(Collision2D collision) {
        if(collision.gameObject.tag.Equals("Enemy")) {
             SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
        } else if(collision.gameObject.tag.Equals("Key")) {
             Destroy(collision.gameObject);
             foundKey = true;
             Debug.Log("Found Key!");
        } else if(collision.gameObject.tag.Equals("Door") && foundKey) {
             SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
             Debug.Log("Level Complete!");
        }
    }

    private void henchmenChase(GameObject currentLight) {
        GameObject[] enemies = GameObject.FindGameObjectsWithTag("Enemy");
        foreach (GameObject enemy in enemies)
        {
            LargeHenchman largeHenchman = enemy.GetComponent<LargeHenchman>();
            if (largeHenchman != null && largeHenchman.lights != null)
            {
                // Check if the list of lights contains the currentLight
                if (largeHenchman.lights.Contains(currentLight))
                {
                    largeHenchman.chasing = true;
                }
            }
        }
    }
}

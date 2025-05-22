using System;
using DefaultNamespace;
using DefaultNamespace.Elements;
using MoreMountains.Feedbacks;
using UnityEngine;
using UnityEngine.InputSystem;
using Utilities;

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

    private GameObject playerSprite;
    private Animator animator;
    public float footstepTime = 0.6f;
    public MMF_Player deathFeedback;
    public MMF_Player footstepFeedback;
    public MMF_Player rollUseFeedback;
    public MMF_Player rollRegenFeedback;
    
    public Transform feetPos;
    public CapsuleCollider2D playerCollider;
    public LayerMask whatIsLight;
    public LayerMask whatIsDeathLight;
    private bool inLight;
    private bool inDeathLight;
    public float checkRadius;
    private float _footstepTimer = 0;
    private float lightTimer = 0;
    private float deathLightTimer = 0;
    private Collider2D currentLightCollider;
    private GameObject currentLight;
    private bool _dead;
    public bool foundKey = false;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        playerSprite = GameObject.Find("PlayerSprite");
        animator = playerSprite.GetComponent<Animator>();


        rollInput.action.performed += context => StartRoll();
    }

    void Update()
    { 
        if (_dead) return;
        // currentLightCollider = Physics2D.OverlapCircle(feetPos.position, checkRadius, whatIsLight);
        // inLight = Physics2D.OverlapCircle(feetPos.position, checkRadius, whatIsLight);
        inDeathLight = Physics2D.OverlapBox(playerCollider.bounds.center, playerCollider.bounds.size, 0f, whatIsDeathLight);

        if(inLight) {
            //currentLight = currentLightCollider.gameObject;
            lightTimer += Time.deltaTime;
            if(lightTimer > 1.5f) {
                Debug.Log("ENEMIES ARE NOW CHASING YOU!!!");
                HenchmenChase(currentLight);
            }
        } else if(inDeathLight) {
            deathLightTimer += Time.deltaTime;
            Debug.Log(lightTimer);
            if(deathLightTimer > 0.1f) {
                GameOver().DontAwait();
            }
        } else {
            if (lightTimer > 0) {
                lightTimer -= Time.deltaTime;
                // Debug.Log(lightTimer);
            } else {
                // Debug.Log("Timer back to zero");
            }
        }
        // Debug.Log("Light Timer: " + lightTimer);

        var prevRollCooldown = rollCooldown;
        rollCooldown += Time.deltaTime;
        if (prevRollCooldown < 1.5f && rollCooldown >= 1.5f)
        {
            rollRegenFeedback.PlayFeedbacks();
        }

        if (!isRolling)
        {
            movement = movementInput.action.ReadValue<Vector2>();
            

            animator.SetFloat("XSpeed", Mathf.Abs(movement.x * moveSpeed));
            animator.SetFloat("YSpeed", Mathf.Abs(movement.y * moveSpeed));

            if (movement.x < -0.1)
                transform.eulerAngles = new Vector3(0, 180, 0);
            else if (movement.x > 0.1)
                transform.eulerAngles = Vector3.zero;

            if (movement.sqrMagnitude != 0)
            {
                _footstepTimer -= Time.deltaTime;
                if (_footstepTimer <= 0)
                {
                    _footstepTimer = footstepTime;
                    footstepFeedback.PlayFeedbacks();
                }
            }
            else
            {
                _footstepTimer = 0f;
            }
        }
    }

    void FixedUpdate()
    {
        if (_dead) return;
        if (!isRolling)
        {
            rb.linearVelocity = movement * moveSpeed;
        } else {
            rb.linearVelocity = movement * rollSpeed;
        }
    }

    private void StartRoll()
    {
        if (!isRolling && rollCooldown >= 1.5f && (Math.Abs(movement.x) > .1f || Math.Abs(movement.y) > .1))
        {
            isRolling = true;
            animator.SetBool("IsRolling", true);
            rollUseFeedback.PlayFeedbacks();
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
            GameOver().DontAwait();
        } else if(collision.gameObject.tag.Equals("Key")) {
            Destroy(collision.gameObject);
            foundKey = true;
            Debug.Log("Found Key!");
        } /*TODO: REMOVE*/else if(collision.gameObject.tag.Equals("Door") && foundKey)
        {
            // NextLevel();
            Debug.LogError("Level Complete! BUT IT'S OBSOLETE WAY OF HANDLING EXITS, USE EXIT SCRIPT");
        } else if (collision.gameObject.TryGetComponent(out NoteTrigger note))
        {
            note.ShowNote();
        }
    }

    private void HenchmenChase(GameObject currentLight) {
        foreach (var henchman in LargeHenchman.Henchmen)
        {
            if (henchman.lights != null)
            {
                // Check if the list of lights contains the currentLight
                if (henchman.lights.Contains(currentLight))
                {
                    henchman.OnTriggerEnter2D(playerCollider);
                }
            }
        }
    }

    private void NextLevel()
    {
        if (gameObject.scene.buildIndex == 10)
        {
            TransitionController.LoadWithTransition(gameObject.scene, "Thanks for playing").DontAwait();
            return;
        }
        TransitionController.LoadWithTransition(gameObject.scene, $"Level {gameObject.scene.buildIndex + 1}").DontAwait();
    }
    
    private async Awaitable GameOver()
    {
        if (_dead) return;
        _dead = true;
        deathFeedback.PlayFeedbacks();
        await AwaitableExtensions.Delay(1000);
        await TransitionController.LoadWithTransition(gameObject.scene, gameObject.scene);
    }

    public void OnRaycastHit(GameObject raySource)
    {
        Debug.Log("Raycast hit");
        currentLight = raySource;
        inLight = true;
    }

    public void OnRaycastExit()
    {
        Debug.Log("Player is no longer being hit by any raycasts!");
        if (inLight)
        {
            inLight = false;
            Debug.Log("Player is no longer in light!");
        }
    }
}
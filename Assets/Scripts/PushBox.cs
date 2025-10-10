using System;
using MrCloak.Player;
using UnityEditor;
using UnityEngine;

public class PushBox : MonoBehaviour
{
    private GameObject player;
    private Rigidbody2D playerRb;
    private PlayerController playerController;
    private GameObject playerSprite;
    private Animator playerAnimator;
    private Vector2 playerPosition;
    private Vector2 boxPosition;
    private bool isPushing = false;
    private FixedJoint2D playerJoint;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Awake()
    {
        // Debug.Log($"PushBox Awake: {gameObject.name}");
    }
    void Start()
    {
        player = GameObject.Find("Player");
        playerSprite = player.transform.Find("PlayerSprite").gameObject;
        playerAnimator = playerSprite.GetComponent<Animator>();
        playerController = player.GetComponent<PlayerController>();
        playerRb = player.GetComponent<Rigidbody2D>();
    }

    // Update is called once per frame
    void Update()
    {
        if (isPushing)
        {
            if (playerRb.linearVelocity.magnitude < 0.2f)
            {
                playerAnimator.speed = 0;
            }
            else
            {
                playerAnimator.speed = 1;
            }
            if (playerController.currentState == PlayerController.MovementState.PushUp)
            {
                Debug.Log("Pushing Up");
                if (playerRb.linearVelocityY < -.2f)
                {
                    playerAnimator.SetBool("IsPulling", true);
                }
                else if (playerRb.linearVelocityY < .2f)
                {
                    playerAnimator.SetBool("IsPulling", false);
                }
            }
            else if (playerController.currentState == PlayerController.MovementState.PushRight)
            {
                Debug.Log("Pushing Right");
                if (playerRb.linearVelocityX < -.2f)
                {
                    playerAnimator.SetBool("IsPulling", true);
                }
                else if (playerRb.linearVelocityX < .2f)
                {
                    playerAnimator.SetBool("IsPulling", false);
                }
            }
            else if(playerController.currentState == PlayerController.MovementState.PushLeft)
            {
                Debug.Log("Pushing Left");
                if (playerRb.linearVelocityX > .2f)
                {
                    playerAnimator.SetBool("IsPulling", true);
                }
                else if (playerRb.linearVelocityX > -.2f)
                {
                    playerAnimator.SetBool("IsPulling", false);
                }
            }
        }
    }

    public void DetermineDirection()
    {
        isPushing = true;
        playerPosition = playerSprite.transform.position;
        boxPosition = transform.position;
        GetComponent<Rigidbody2D>().constraints = RigidbodyConstraints2D.FreezeRotation;
        playerJoint = player.AddComponent<FixedJoint2D>();
        playerJoint.connectedBody = GetComponent<Rigidbody2D>();
        playerJoint.autoConfigureConnectedAnchor = false;
        playerController.canFlip = false;
        playerController.canRoll = false;
        playerController.moveSpeed = 1.4f;



        if (playerPosition.y < boxPosition.y)
        {
            // Debug.Log("Player is below box");
            playerAnimator.Play("PlayerPushFront");
            playerJoint.anchor = Vector2.zero;
            playerJoint.connectedAnchor = Vector2.zero;
            playerController.currentState = PlayerController.MovementState.PushUp;
        }
        else if (playerPosition.y - boxPosition.y > .642f)
        {
            // Debug.Log("Player is above box");
            playerAnimator.Play("PlayerPushBack");
            playerJoint.anchor = new Vector2(0, -1.3f);
            playerJoint.connectedAnchor = Vector2.zero;
            playerController.currentState = PlayerController.MovementState.PushDown;
        }
        else if (playerPosition.x < boxPosition.x)
        {
            // Debug.Log("Player is left of box");
            playerAnimator.Play("PlayerPush");
            playerJoint.anchor = new Vector2(1.25f, -1f);
            playerJoint.connectedAnchor = Vector2.zero;
            playerController.currentState = PlayerController.MovementState.PushRight;

            if (player.transform.eulerAngles.y == 180)
                player.transform.eulerAngles = Vector3.zero;
        }
        else if (playerPosition.x > boxPosition.x)
        {
            // Debug.Log("Player is right of box");
            playerAnimator.Play("PlayerPush");
            playerJoint.anchor = new Vector2(-1.22f, -1f);
            playerJoint.connectedAnchor = Vector2.zero;
            playerController.currentState = PlayerController.MovementState.PushLeft;

            if (player.transform.eulerAngles.y == 0)
                player.transform.eulerAngles = new Vector3(0, 180, 0);
        }
        else
        {
            Debug.Log("somehow player is none of these four directions");
            Debug.Log("Player y position: " + playerPosition.y);
            Debug.Log("Box y position: " + boxPosition.y);
        }
    }

    public void Release()
    {
        Debug.Log("Released box");
        Destroy(playerJoint);
        isPushing = false;
        playerAnimator.Play("PlayerIdle");
        playerAnimator.SetBool("IsPulling", false);
        playerAnimator.speed = 1;
        GetComponent<Rigidbody2D>().constraints = RigidbodyConstraints2D.FreezeAll;
        playerController.canFlip = true;
        playerController.canRoll = true;
        playerController.moveSpeed = 6;
        playerController.currentState = PlayerController.MovementState.Regular;
    }
}

using System;
using MrCloak.Player;
using UnityEditor;
using UnityEngine;

public class PushBox : MonoBehaviour
{
    private GameObject player;
    private PlayerController playerController;
    private GameObject playerSprite;
    private Animator playerAnimator;
    private Vector2 playerPosition;
    private Vector2 boxPosition;
    private bool isPushing = false;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        player = GameObject.Find("Player");
        playerSprite = player.transform.Find("PlayerSprite").gameObject;
        playerAnimator = playerSprite.GetComponent<Animator>();
        playerController = player.GetComponent<PlayerController>();
    }

    // Update is called once per frame
    void Update()
    {
        if (isPushing)
        {
            GetComponent<Rigidbody2D>().linearVelocity = player.GetComponent<Rigidbody2D>().linearVelocity;
            
            if (player.GetComponent<Rigidbody2D>().linearVelocity == Vector2.zero)
            {
                playerAnimator.speed = 0;
            }
            else
            {
                playerAnimator.speed = 1;
            }
        }
    }

    public void DetermineDirection()
    {
        isPushing = true;
        playerPosition = playerSprite.transform.position;
        boxPosition = transform.position;
        GetComponent<Rigidbody2D>().constraints = RigidbodyConstraints2D.FreezeRotation;
        
        if (playerPosition.y < boxPosition.y)
        {
            Debug.Log("Player is below box");
            playerAnimator.Play("PlayerPushFront");
        }
        else if (playerPosition.y - boxPosition.y > .642f)
        {
            Debug.Log("Player is above box");
        }
        else if (playerPosition.x < boxPosition.x)
        {
            Debug.Log("Player is left of box");
        }
        else if (playerPosition.x > boxPosition.x)
        {
            Debug.Log("Player is right of box");
        }
        else
        {
            Debug.Log("somehow player is none of these four directions");
            Debug.Log("Player y position: " + playerPosition.y);
            Debug.Log("Box y position: " + boxPosition.y);
        }
    }

    public void ResetToIdle()
    {
        playerAnimator.Play("PlayerIdle");
    }

    public void OnTriggerExit2D(Collider2D other)
    {
        ResetToIdle();
    }
}

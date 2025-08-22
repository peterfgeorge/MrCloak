using System;
using MrCloak.Player;
using UnityEditor;
using UnityEngine;

public class PushBox : MonoBehaviour
{
    PlayerController playerController;
    private GameObject playerSprite;
    private Vector2 playerPosition;
    private Vector2 boxPosition;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        GameObject player = GameObject.Find("Player");
        playerSprite = player.transform.Find("PlayerSprite").gameObject;
        playerController = player.GetComponent<PlayerController>();
    }

    // Update is called once per frame
    void Update()
    {

    }

    public void DetermineDirection()
    {
        playerPosition = playerSprite.transform.position;
        boxPosition = transform.position;
        if (playerPosition.y < boxPosition.y)
        {
            Debug.Log("Player is below box");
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
}

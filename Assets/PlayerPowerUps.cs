using MrCloak.Enemies;
using MrCloak.Player;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerPowerUps : MonoBehaviour
{
    public PowerUpType powerUpType;
    private bool actionInProgress;
    private Animator animator;
    private GameObject player;
    private PlayerController playerController;
    void Start()
    {
        powerUpType = PowerUpType.None;
        animator = GetComponent<Animator>();
        player = transform.parent.gameObject;
        playerController = player.GetComponent<PlayerController>();
    }

    void Update()
    {
        if (Keyboard.current.qKey.wasPressedThisFrame && powerUpType != PowerUpType.None && !actionInProgress)
        {
            if (powerUpType == PowerUpType.Blowhorn)
            {
                Debug.Log("Blowhorn activated!");
                animator.Play("PlayerBlowhorn");
                playerController.moveSpeed = 0;
                playerController.canRoll = false;
                playerController.canFlip = false;
            }
            else if (powerUpType == PowerUpType.Invisibility)
            {
                Debug.Log("Invisibility activated!");
                // Invisibility will be implemented here when we create it
            }
            actionInProgress = true;
        }
    }

    private void Blowhorn()
    {
        Debug.Log(player);
        Debug.Log("Blowhorn effect triggered!");
        // Implement blowhorn effect here (e.g., alert guards, stun enemies, etc.)
        LargeHenchman.AlertAllHenchmen();
        animator.Play("PlayerIdle");
        actionInProgress = false;
        playerController.moveSpeed = 6;
        playerController.canRoll = true;
        playerController.canFlip = true;
    }

}

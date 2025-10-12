using MrCloak.Enemies;
using MrCloak.Player;
using UnityEngine;
using UnityEngine.InputSystem;
using MrCloak.Saving;

public class PlayerPowerUps : MonoBehaviour
{
    public PowerUpType powerUpType;
    private bool actionInProgress;
    private Animator animator;
    private GameObject player;
    private PlayerController playerController;
    public GameObject currentHole;
    public PowerUpUI powerUpUI;
    public float noiseRange = 30f;

    void Start()
    {
        powerUpType = PowerUpType.None;
        animator = GetComponent<Animator>();
        player = transform.parent.gameObject;
        playerController = player.GetComponent<PlayerController>();
        powerUpType = SaveData.Active.data.currentPowerUp;
        powerUpUI = GameObject.Find("Gameplay Group/PowerUp").GetComponent<PowerUpUI>();
    }

    void Update()
    {
        if (Keyboard.current.qKey.wasPressedThisFrame && powerUpType != PowerUpType.None && !actionInProgress)
        {
            if (powerUpType == PowerUpType.Blowhorn)
            {
                //Debug.Log("Blowhorn activated!");
                animator.Play("PlayerBlowhorn");
                playerController.CantMove();
                powerUpUI.cooldownAmount = 4f;
            }
            else if (powerUpType == PowerUpType.Invisibility)
            {
                Debug.Log("Invisibility Cloak activated!");
                powerUpUI.cooldownAmount = 5f;
                InvisibilityCloak();
            }
            actionInProgress = true;
            powerUpUI.EmptyImage();
            powerUpUI.StartCooldownFillImage();
        }
    }

    private void Blowhorn()
    {
        Debug.Log(player);
        //Debug.Log("Blowhorn effect triggered!");
        // Implement blowhorn effect here (e.g., alert guards, stun enemies, etc.)
        Vector2 noisePosition = transform.position;
        LargeHenchman.AlertAllHenchmen(noisePosition, noiseRange);
        //Debug.Log($"Noise triggered at {noisePosition} — alerting nearby henchmen!");
        animator.Play("PlayerIdle");
        actionInProgress = false;
        playerController.CanMove();
    }

    private void InvisibilityCloak()
    {
        Debug.Log("Invisibility effect triggered!");
        player.GetComponent<Rigidbody2D>().excludeLayers |= LayerMask.GetMask("Ignore Raycast");
        GetComponent<SpriteRenderer>().color = new Color(1f, 1f, 1f, 0.6f);
        Invoke("RemoveInvisibility", 5f); // Invisibility lasts for 5 seconds
    }
    private void RemoveInvisibility()
    {
        Debug.Log("Invisibility effect ended!");
        player.GetComponent<Rigidbody2D>().excludeLayers &= ~LayerMask.GetMask("Ignore Raycast");
        GetComponent<SpriteRenderer>().color = new Color(1f, 1f, 1f, 1f);
        actionInProgress = false;
    }

    private void Dig()
    {
        if (currentHole != null)
        {
            currentHole.GetComponent<CheckpointHole>().ChangeHoleSprite();
        }
    }

    private void PlayerCanMove()
    {
        if (playerController.previousMoveSpeed <= 0)
        {
            playerController.previousMoveSpeed = 6f;
        }
        playerController.CanMove();
        playerController.EnableHitboxes();
    }
}

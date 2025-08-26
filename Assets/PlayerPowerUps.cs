using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerPowerUps : MonoBehaviour
{
    public PowerUpType powerUpType;
    private bool actionInProgress;
    private Animator animator;
    void Start()
    {
        powerUpType = PowerUpType.None;
        animator = GetComponent<Animator>();
    }

    void Update()
    {
        if (Keyboard.current.qKey.wasPressedThisFrame && powerUpType != PowerUpType.None && !actionInProgress)
        {
            if (powerUpType == PowerUpType.Blowhorn)
            {
                Debug.Log("Blowhorn activated!");
                animator.Play("PlayerBlowhorn");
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
        Debug.Log("Blowhorn effect triggered!");
        // Implement blowhorn effect here (e.g., alert guards, stun enemies, etc.)
    }

}

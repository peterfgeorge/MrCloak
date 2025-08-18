using MrCloak.Player;
using UnityEngine;

public class Chest : MonoBehaviour
{
    private Animator animator;
    private collectiblePickup collectiblePickup;

    void Start()
    {
        animator = GetComponentInChildren<Animator>();
        collectiblePickup = GetComponent<collectiblePickup>();
    }

    public void Open()
    {
        Debug.Log("Chest opened!");
        if (animator != null)
        {
            animator.SetTrigger("Open");
            Destroy(collectiblePickup);
        }
    }
}

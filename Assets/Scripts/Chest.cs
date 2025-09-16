using MrCloak.Player;
using UnityEngine;

public class Chest : MonoBehaviour
{
    private Animator animator;
    private collectiblePickup collectiblePickup;
    private CoinSpawner coinSpawner;
    private CoinType coinType;

    public bool locked = false;

    void Start()
    {
        animator = GetComponentInChildren<Animator>();
        collectiblePickup = GetComponent<collectiblePickup>();
        coinSpawner = GetComponentInChildren<CoinSpawner>();
        coinType = coinSpawner.spawnType;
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

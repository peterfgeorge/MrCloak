using MrCloak.Player;
using UnityEngine;

public class Chest : MonoBehaviour
{
    private Animator animator;
    private collectiblePickup collectiblePickup;
    private CoinSpawner coinSpawner;
    public CoinType coinType;

    public bool locked = false;
    private PlayerController player;

    void Start()
    {
        animator = GetComponentInChildren<Animator>();
        collectiblePickup = GetComponent<collectiblePickup>();
        player = GameObject.Find("Player").GetComponent<PlayerController>();
        coinSpawner = GetComponentInChildren<CoinSpawner>();
        coinType = coinSpawner.spawnType;
    }

    public void Open()
    {
        if (locked)
        {
            player.chestKeys[coinType.ToString()]--;
            locked = false;
        }
        Debug.Log("Chest opened!");
        if (animator != null)
        {
            animator.SetTrigger("Open");
            Destroy(collectiblePickup);
        }
    }

  void OnTriggerEnter2D(Collider2D collision)
  {
        if (collision.CompareTag("Player") && locked)
        {
            
        }
  }
}

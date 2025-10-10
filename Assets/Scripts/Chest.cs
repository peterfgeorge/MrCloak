using FMOD;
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
    public bool opened = false;

    private CapsuleCollider2D capsuleCollider2D;

    void Awake()
    {
        animator = GetComponentInChildren<Animator>();
        collectiblePickup = GetComponent<collectiblePickup>();
        player = GameObject.Find("Player").GetComponent<PlayerController>();
        coinSpawner = GetComponentInChildren<CoinSpawner>();
        coinType = coinSpawner.spawnType;
        capsuleCollider2D = GetComponent<CapsuleCollider2D>();
    }
    void Start()
    {
        if (opened)
        {
            AlreadyOpened();
        }
    }

    public void Open()
    {
        if (locked)
        {
            player.chestKeys[coinType.ToString()]--;
            locked = false;
        }
        //Debug.Log("Chest opened!");
        if (animator != null)
        {
            animator.SetTrigger("Open");
            player.interactableObjects.Remove(gameObject);
            Destroy(collectiblePickup);
            opened = true;
        }
    }

    void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player") && locked)
        {

        }
    }

    public void AlreadyOpened()
    {
        if (collectiblePickup != null)
            collectiblePickup.enabled = false;
        if(capsuleCollider2D != null)
            capsuleCollider2D.enabled = false;

        animator.SetTrigger("Open");

        animator.Update(0f);

        AnimatorStateInfo stateInfo = animator.GetCurrentAnimatorStateInfo(0);

        animator.Play(stateInfo.fullPathHash, 0, 1f);
        animator.Update(0f);

        // animator.speed = 0f;
    }
}

using UnityEngine;
using System.Collections;
using MrCloak.Player;
using FMOD;

public class CheckpointHole : MonoBehaviour
{

    public Sprite[] sprites;
    private SpriteRenderer currentSprite;
    int currentSpriteIndex = 0;
    bool holeDug = false;
    private GameObject player;
    private Rigidbody2D playerRb;
    private PlayerController playerController;
    private GameObject playerSprite;
    private Animator playerAnimator;
    private Vector2 playerPosition;
    private Vector2 leftHolePosition;
    private Vector2 rightHolePosition;
    private collectiblePickup collectiblePickup;
    void Start()
    {
        currentSprite = GetComponentInChildren<SpriteRenderer>();
        leftHolePosition = transform.GetChild(1).position;
        rightHolePosition = transform.GetChild(2).position;

        player = GameObject.Find("Player");
        playerSprite = player.transform.Find("PlayerSprite").gameObject;
        playerAnimator = playerSprite.GetComponent<Animator>();
        playerController = player.GetComponent<PlayerController>();
        playerRb = player.GetComponent<Rigidbody2D>();

        collectiblePickup = GetComponent<collectiblePickup>();
    }

    // Update is called once per frame
    void Update()
    {
        if (playerAnimator.GetCurrentAnimatorStateInfo(0).IsName("PlayerDig") && (playerAnimator.GetFloat("XSpeed") > 0 || playerAnimator.GetFloat("YSpeed") > 0))
        {
            playerAnimator.Play("PlayerIdle");
        }
    }

    public void ChangeHoleSprite()
    {
        if (currentSpriteIndex < sprites.Length - 1)
        {
            currentSpriteIndex++;
            currentSprite.sprite = sprites[currentSpriteIndex];
        }
        else
        {
            holeDug = true;
            collectiblePickup.message = "[E] Go in hole >:)";
            collectiblePickup.onPickup.RemoveAllListeners();
            collectiblePickup.onPickup.AddListener(this.PlayerDig); // ADD WHEN READY
        }
    }
    public void PlayerDig()
    {
        if (!holeDug && playerController.currentState == PlayerController.MovementState.Regular)
        {
            if (player.transform.position.x < transform.position.x)
            {
                player.transform.position = leftHolePosition;
            }
            else
            {
                player.transform.rotation = Quaternion.Euler(0f, 180f, 0f);
                player.transform.position = rightHolePosition;
            }
            playerSprite.GetComponent<PlayerPowerUps>().currentHole = gameObject;
            playerAnimator.Play("PlayerDig");
        }
    }
}

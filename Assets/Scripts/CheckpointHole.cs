using UnityEngine;
using System.Collections;
using MrCloak.Player;
using FMOD;
using MrCloak.Saving;
using UnityEngine.SceneManagement;
using System.Linq;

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
    public CheckpointHole endingHole;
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

        //if the checkpoint has been gotten, make it so the hole is shown and prompt is updated with a reusable method

        // if (endingHole == null)
        // {
        //     endingHole = GameObject.Find("HomeHole").GetComponent<CheckpointHole>();
        // }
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

        if (currentSpriteIndex == sprites.Length - 1)
        {
            AddCheckpoint();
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

    public void AddCheckpoint()
    {
        holeDug = true;
        collectiblePickup.message = "[E] Go in hole >:)";
        collectiblePickup.onPickup.RemoveAllListeners();
        // collectiblePickup.onPickup.AddListener(this.PlayerDig); // ADD WHEN READY

        Scene levelScene = Enumerable.Range(0, SceneManager.sceneCount)
            .Select(i => SceneManager.GetSceneAt(i))
            .FirstOrDefault(s => s.name.StartsWith("Level") && s.isLoaded);

        var currentLevel = SaveData.Active.data.levels.Find(l => l.levelName == levelScene.name);
        //UnityEngine.Debug.Log("current level" + currentLevel.levelName);
        currentLevel.AddCheckpoint(this, currentLevel);
    }
}

using UnityEngine;
using MrCloak.Player;
using MrCloak.Saving;
using UnityEngine.SceneManagement;
using System.Linq;
using System.Collections;
using MoreMountains.Feedbacks;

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
    private MMF_Player rumbleFeedback;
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

        rumbleFeedback = GameObject.Find("DiggingFeedback").GetComponent<MMF_Player>();

        Scene levelScene = Enumerable.Range(0, SceneManager.sceneCount)
            .Select(i => SceneManager.GetSceneAt(i))
            .FirstOrDefault(s => s.name.StartsWith("Level") && s.isLoaded);

        var currentLevel = SaveData.Active.data.levels.Find(l => l.levelName == levelScene.name);
        if (currentLevel != null && currentLevel.checkpoints != null)
        {
            // check if any checkpoint in this level matches the current checkpoint’s name
            bool hasCheckpoint = currentLevel.checkpoints
                .Any(cp => cp.checkpointName == this.name);

            if (hasCheckpoint)
            {
                ConvertToOpenHole(currentLevel);
            }
        }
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
                player.transform.rotation = Quaternion.Euler(0f, 0f, 0f);
                player.transform.position = leftHolePosition;
            }
            else
            {
                player.transform.rotation = Quaternion.Euler(0f, -180f, 0f);
                player.transform.position = rightHolePosition;
            }
            playerSprite.GetComponent<PlayerPowerUps>().currentHole = gameObject;
            playerAnimator.Play("PlayerDig");
        }
    }

    public void AddCheckpoint()
    {
        playerAnimator.Play("PlayerIdle");
        Scene levelScene = Enumerable.Range(0, SceneManager.sceneCount)
            .Select(i => SceneManager.GetSceneAt(i))
            .FirstOrDefault(s => s.name.StartsWith("Level") && s.isLoaded);

        var currentLevel = SaveData.Active.data.levels.Find(l => l.levelName == levelScene.name);
        //UnityEngine.Debug.Log("current level" + currentLevel.levelName);
        currentLevel.AddCheckpoint(this, currentLevel);

        ConvertToOpenHole(currentLevel);
        ShovelUsed();
    }

    public void ConvertToOpenHole(LevelData currentLevel)
    {
        holeDug = true;
        collectiblePickup.objectType = collectiblePickup.ObjectType.Normal;
        collectiblePickup.onPickup.RemoveAllListeners();
        collectiblePickup.message = "[E] Enter hole >:)";
        collectiblePickup.onPickup.AddListener(this.EnterHoleWrapper);

        currentSprite.sprite = sprites[sprites.Length - 1];

        GameObject homeHole = Resources
            .FindObjectsOfTypeAll<GameObject>()
            .FirstOrDefault(go => go.name == "HomeHole");

        if (homeHole != null)
        {
            // Activate it if inactive
            if (!homeHole.activeSelf)
            {
                homeHole.SetActive(true);

                // Move it to the last checkpoint
                if (currentLevel != null && currentLevel.checkpoints.Count > 0)
                {
                    var lastCheckpoint = currentLevel.checkpoints[currentLevel.checkpoints.Count - 1];
                    homeHole.GetComponent<CheckpointHole>().endingHole = GetComponent<CheckpointHole>();
                }
            }
        }

        if (endingHole == null)
        {
            endingHole = homeHole.GetComponent<CheckpointHole>();
        }
    }

    public void ShovelUsed()
    {
        player.GetComponent<PlayerController>().hasShovel = false;
        GameObject gameplayGroup = GameObject.Find("Gameplay Group");
        gameplayGroup.GetComponentInChildren<ShovelUI>()?.ShovelUsed();
    }

    public void EnterHoleWrapper()
    {
        StartCoroutine(EnterHole());
    }

    public IEnumerator EnterHole()
    {
        UnityEngine.Debug.Log("Entered Hole >:)");

        playerController.CantMove();
        playerController.DisableHitboxes();

        if (player.transform.position.x < transform.position.x)
        {
            player.transform.rotation = Quaternion.Euler(0f, 0f, 0f);
        }
        else
        {
            player.transform.rotation = Quaternion.Euler(0f, -180f, 0f);
        }

        playerAnimator.Play("PlayerCrouch");
        yield return new WaitForSeconds(0.1f);
        playerAnimator.Play("PlayerJump");

        Vector3 startPos = player.transform.position;
        Vector3 targetPos = new Vector3(transform.position.x, transform.position.y, startPos.z); 
        float landingOffset = .3f; // how much lower the player lands relative to start

        float parabolaHeight = 1.2f;        // max height above start
        float parabolaDuration = 0.7f;    // total jump time
        float elapsed = 0f;
        float fadeStartTime = 0f;

        bool playedJump2 = false;
        bool playedFall = false;
        bool fadingOut = false;

        while (elapsed < parabolaDuration)
        {
            elapsed += Time.deltaTime;
            float t = Mathf.Clamp01(elapsed / parabolaDuration);

            // Parabola function: rise then fall
            float height = 4 * parabolaHeight * t * (1 - t);

            // Apply landing offset so player ends lower
            float yPos = startPos.y + height - landingOffset * t; 

            // X movement
            float xLerp = Mathf.Lerp(startPos.x, transform.position.x, t);

            player.transform.position = new Vector3(xLerp, yPos, startPos.z);

            // Switch to Jump2 animation near top
            if (!playedJump2 && t > 0.45f && t < 0.55f)
            {
                playerAnimator.Play("PlayerJump2");
                playedJump2 = true;
            }

            // Switch to Fall animation and start fade-out
            if (!playedFall && t > 0.6f)
            {
                playerAnimator.Play("PlayerFall");
                playedFall = true;

                fadeStartTime = elapsed;
                fadingOut = true;
            }

            // Fade out as before
            if (fadingOut)
            {
                float fadeElapsed = elapsed - fadeStartTime;
                float fadeDuration = parabolaDuration - fadeStartTime;

                float alpha = 1f - Mathf.Clamp01(fadeElapsed / fadeDuration);
                SetSpriteAlpha(playerSprite, alpha);
            }

            yield return null;
        }

        // Ensure fully invisible at end
        SetSpriteAlpha(playerSprite, 0f);

        // ----------------------------
        // MOVE TOWARDS NEXT HOLE
        // ----------------------------
        yield return new WaitForSeconds(.5f);

        float travelSpeed = 7f;
        Vector3 endingHolePos = endingHole.transform.position;
        while (Vector3.Distance(player.transform.position, endingHolePos) > 0.05f)
        {
            player.transform.position = Vector3.MoveTowards(player.transform.position, endingHolePos, travelSpeed * Time.deltaTime);
            if (!rumbleFeedback.IsPlaying )
            {
                rumbleFeedback.PlayFeedbacks();
            }
            yield return null;
        }

        rumbleFeedback.StopFeedbacks();
        yield return new WaitForSeconds(0.1f);

        // ----------------------------
        // EXIT JUMP SEQUENCE
        // ----------------------------
        Vector3 exitStartPos = endingHole.transform.position;
        Vector3 exitTargetPos = exitStartPos + new Vector3(0f, 2f, 0f); // a bit above hole
        float exitHeight = 1.4f;
        float exitDuration = .8f;
        float exitElapsed = 0f;

        // Play "PlayerJump" as he bursts upward
        playerAnimator.Play("PlayerJump");

        while (exitElapsed < exitDuration)
        {
            exitElapsed += Time.deltaTime;
            float t = Mathf.Clamp01(exitElapsed / exitDuration);

            // Parabola upwards then down
            float height = 4 * exitHeight * t * (1 - t);
            float yPos = exitStartPos.y + height;

            player.transform.position = new Vector3(exitStartPos.x, yPos, exitStartPos.z);

            // Fade in sprite as he emerges
            float alpha = Mathf.Clamp01(t * 2f); // faster fade
            SetSpriteAlpha(playerSprite, alpha);

            // Switch to fall animation near the descent
            if (t > 0.6f && playerAnimator.GetCurrentAnimatorStateInfo(0).IsName("PlayerJump"))
            {
                playerAnimator.Play("PlayerFall");
            }

            yield return null;
        }
        playerAnimator.Play("PlayerIdle");
        playerController.CanMove();
        playerController.EnableHitboxes();

        // Save progress
        Scene levelScene = Enumerable.Range(0, SceneManager.sceneCount)
            .Select(i => SceneManager.GetSceneAt(i))
            .FirstOrDefault(s => s.name.StartsWith("Level") && s.isLoaded);

        var currentLevel = SaveData.Active.data.levels.Find(l => l.levelName == levelScene.name);
        currentLevel.UpdateOnSave(currentLevel);
    }
    
    private void SetSpriteAlpha(GameObject spriteObj, float alpha)
    {
        var sr = spriteObj.GetComponent<SpriteRenderer>();
        if (sr != null)
        {
            Color c = sr.color;
            c.a = Mathf.Clamp01(alpha);
            sr.color = c;
        }
    }
}

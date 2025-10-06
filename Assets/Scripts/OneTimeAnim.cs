using UnityEngine;
using MrCloak.Saving;
using MrCloak.Player;
using System.Threading.Tasks; // for Task and async/await

public class OneTimeAnim : MonoBehaviour
{
    GameObject player;
    PlayerController playerController;
    Animator playerAnimator;
    public float waitTime = 4f;
    public string animationName = "PlayerGettingUp";
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    async void Start()
    {
        if (!SaveData.Active.data.oneTimeCutscenes.Contains(gameObject.name))
        {
            await PlayCutscene();
        }
    }

    // Update is called once per frame
    void Update()
    {

    }

    public async Task PlayCutscene()
    {
        player = GameObject.Find("Player");
        playerController = player.GetComponent<PlayerController>();
        HasShovel();
        playerAnimator = player.GetComponentInChildren<Animator>();
        playerController.CantMove();
        playerController.DisableHitboxes();
        playerAnimator.Play(animationName);
        playerAnimator.speed = 0f;

        // Wait either 4 seconds OR until player presses any key/button
        float waitTime = 4f;
        float timer = 0f;

        while (timer < waitTime)
        {
            timer += Time.deltaTime;

            if (Input.anyKeyDown) // player pressed a key/button
            {
                break;
            }

            await Task.Yield(); // wait for next frame
        }

        // Unfreeze animation
        playerAnimator.speed = 1f;

        SaveData.Active.data.oneTimeCutscenes.Add(gameObject.name);
    }
    public void HasShovel()
    {
        playerController.hasShovel = true;
        Debug.Log("Key found! Updating UI...");
        GameObject gameplayGroup = GameObject.Find("Gameplay Group");
        gameplayGroup.GetComponentInChildren<ShovelUI>()?.ShovelAcquired();
    }
}

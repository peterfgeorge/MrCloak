using System;
using System.Collections.Generic;
using System.Linq;
using FMODUnity;
using MoreMountains.Feedbacks;
using MrCloak.Enemies;
using MrCloak.Light;
using MrCloak.Systems;
using MrCloak.Utilities.Extensions;
using Sirenix.OdinInspector;
using UnityEngine;
using UnityEngine.InputSystem;
using MrCloak.Saving;
using UnityEngine.SceneManagement;

namespace MrCloak.Player
{
    public class PlayerController : MonoBehaviour
    {
        public float moveSpeed = 5f;
        public float rollSpeed = 8f;
        public float previousMoveSpeed;
        private float previousRollSpeed;
        private float acceleration = 35f;
        private float deceleration = 95f;
        public InputActionReference movementInput;
        public InputActionReference rollInput;

        private Rigidbody2D rb;
        private Vector2 movement;
        public bool isRolling;
        public float rollCooldown = 1.5f;
        public bool canFlip = true;
        public bool canRoll = true;

        private GameObject playerSprite;
        private Animator animator;
        public float footstepTime = 0.6f;
        public EventReference footstepEvent;

        public MMF_Player deathFeedback;
        public MMF_Player lightFeedback;
        public MMF_Player rollUseFeedback;
        public MMF_Player rollRegenFeedback;

        public CapsuleCollider2D playerCollider;
        public LayerMask whatIsDeathLight;

        private bool inDeathLight;
        private float _footstepTimer = 0;
        public float lightTimer = 0;
        private float deathLightTimer = 0;
        private bool _dead;
        [SerializeField, ReadOnly]
        private List<LightDetection> _lights = new();
        public bool foundKey = false;
        public bool hasShovel = false;
        public List<GameObject> interactableObjects = new();
        public Dictionary<string, int> chestKeys = new Dictionary<string, int>
        {
            { "Gold", 0 },
            { "Silver", 0 },
            { "Bronze", 0 },
            { "Special", 0 }
        };

        private bool _wasInLight;
        public bool guardsHaveBeenAlerted = false;

        public enum MovementState
        {
            Regular,
            PushRight,
            PushLeft,
            PushUp,
            PushDown
        }
        public MovementState currentState = MovementState.Regular;
        public PowerUpUI rollUI;

        void Start()
        {
            Time.timeScale = 1f;
            rb = GetComponent<Rigidbody2D>();
            playerSprite = GameObject.Find("PlayerSprite");
            animator = playerSprite.GetComponent<Animator>();
            previousMoveSpeed = moveSpeed;
            previousRollSpeed = rollSpeed;

            rollUI = GameObject.Find("Gameplay Group/Roll").GetComponent<PowerUpUI>();
            rollUI.cooldownAmount = rollCooldown/2;

            LevelData.RegisterIfNeeded(gameObject.scene, SaveData.Active.data); // this should probably be moved to a game manager script
            Scene levelScene = Enumerable.Range(0, SceneManager.sceneCount)
                .Select(i => SceneManager.GetSceneAt(i))
                .FirstOrDefault(s => s.name.StartsWith("Level") && s.isLoaded);
            var currentLevel = SaveData.Active.data.levels.Find(l => l.levelName == levelScene.name);
            if (currentLevel != null && currentLevel.freshEntry)
                currentLevel.UpdateOnLevelEntry(currentLevel);
            else if (currentLevel != null)
                currentLevel.UpdateOnLevelLoad(gameObject, currentLevel); // updates chests and player location to be correct if players gotten a checkpoint
        }

        private void OnEnable()
        {
            movementInput.action.Enable();
            rollInput.action.Enable();
            rollInput.action.performed += StartRoll;
        }

        private void OnDisable()
        {
            movementInput.action.Disable();
            rollInput.action.Disable();
            rollInput.action.performed -= StartRoll;
        }

        void Update()
        {
            if (_dead) return;
            //todo: move to dead light script
            inDeathLight = Physics2D.OverlapBox(playerCollider.bounds.center, playerCollider.bounds.size, 0f, whatIsDeathLight);

            var inLight = _lights.Any();
            if (_wasInLight != inLight)
            {
                lightFeedback.SetDirection(inLight ? MMFeedbacks.Directions.TopToBottom : MMFeedbacks.Directions.BottomToTop);
                lightFeedback.PlayFeedbacks();
            }
            _wasInLight = inLight;

            if (inLight)
            {

                if ((lightTimer > .75f) && !guardsHaveBeenAlerted)
                {
                    //todo: add timer
                    LargeHenchman.AlertAllHenchmen(_lights);
                    guardsHaveBeenAlerted = true;
                }
                else if (!guardsHaveBeenAlerted)
                {
                    // Check if any light is named "FlashlightGuy"
                    bool hasFlashlightGuy = _lights.Any(light => light.name == "FlashlightGuy");

                    // Increase timer with multiplier if FlashlightGuy is present
                    lightTimer += Time.deltaTime * (hasFlashlightGuy ? 2f : 1f);
                }

                if (lightTimer <= 0.75f && guardsHaveBeenAlerted)
                {
                    // Reset the alert state if the light timer goes below threshold
                    guardsHaveBeenAlerted = false;
                }
            }
            else if (_lights.Any(light => light.lightSourceType == LightSourceType.Flashlight))
            {
                deathLightTimer += Time.deltaTime;
                if (deathLightTimer > 0.1f)
                {
                    // GameOver().DontAwait(); this has been taken out of the game, was only in gamejam version
                }
            }
            else if (lightTimer > 0)
            {
                lightTimer -= Time.deltaTime;
            }

            var prevRollCooldown = rollCooldown;
            rollCooldown += Time.deltaTime;
            if (prevRollCooldown < 1.5f && rollCooldown >= 1.5f)
            {
                rollRegenFeedback.PlayFeedbacks();
            }

            if (!isRolling)
            {
                movement = movementInput.action.ReadValue<Vector2>();


                animator.SetFloat("XSpeed", Mathf.Abs(movement.x * moveSpeed));
                animator.SetFloat("YSpeed", Mathf.Abs(movement.y * moveSpeed));

                if (movement.sqrMagnitude != 0)
                {
                    _footstepTimer -= Time.deltaTime;
                    if (_footstepTimer <= 0)
                    {
                        _footstepTimer = footstepTime;
                        RuntimeManager.PlayOneShot(footstepEvent);
                    }
                }
                else
                {
                    _footstepTimer = 0f;
                }
            }
        }

        void FixedUpdate()
        {
            if (_dead) return;

            Vector2 adjustedMovement = ApplyMovementRestrictions(movement);
            float targetSpeed = isRolling ? rollSpeed : moveSpeed;
            Vector2 targetVelocity = adjustedMovement.normalized * targetSpeed;

            // Determine if we're accelerating or decelerating
            float rate = (movement.sqrMagnitude > 0.01f) ? acceleration : deceleration;

            rb.linearVelocity = Vector2.MoveTowards(rb.linearVelocity, targetVelocity, rate * Time.fixedDeltaTime);

            if (movement.x < -0.1 && canFlip)
                transform.eulerAngles = new Vector3(0, 180, 0);
            else if (movement.x > 0.1 && canFlip)
                transform.eulerAngles = Vector3.zero;
        }

        private Vector2 ApplyMovementRestrictions(Vector2 input)
        {
            switch (currentState)
            {
                case MovementState.Regular:
                    return input;

                case MovementState.PushRight:
                case MovementState.PushLeft:
                    // Only allow left/right and diagonals that include horizontal
                    return new Vector2(input.x, (input.x != 0) ? input.y : 0f);

                case MovementState.PushUp:
                case MovementState.PushDown:
                    // Only allow up/down and diagonals that include vertical
                    return new Vector2((input.y != 0) ? input.x : 0f, input.y);

                default:
                    return input;
            }
        }

        private void StartRoll(InputAction.CallbackContext callbackContext)
        {
            if (!canRoll) return;
            if (!isRolling && rollCooldown >= 1.5f && (Math.Abs(movement.x) > .1f || Math.Abs(movement.y) > .1))
            {
                isRolling = true;
                animator.SetBool("IsRolling", true);
                if (rollUseFeedback)
                    rollUseFeedback.PlayFeedbacks();
                rollUI.EmptyImage();
            }
        }

        public void EndRoll() // Called by animation event
        {
            isRolling = false;
            animator.SetBool("IsRolling", false);
            rollCooldown = 0;
            rollUI.StartCooldownFillImage();
        }

        void OnCollisionEnter2D(Collision2D collision)
        {
            // Debug.Log($"Collision with {collision.gameObject.name} ({collision.gameObject.tag})");
            if (collision.gameObject.tag.Equals("Enemy"))
            {
                // GameOver().DontAwait();
                // LargeHenchman.ChasingHenchmen.Clear();
                string causeOfDeath = collision.gameObject.name;
                GameOver(causeOfDeath).DontAwait();
            }
            else if (collision.gameObject.tag.Equals("Key"))
            {
                Destroy(collision.gameObject);
                foundKey = true;
                Debug.Log("Found Key!");
            }
            else if (collision.gameObject.tag.Equals("Shovel") && !hasShovel)
            {
                Destroy(collision.gameObject);
                hasShovel = true;
                Debug.Log("Found Shovel!");
            }
        }

        private async Awaitable GameOver(string causeOfDeath)
        {
            if (_dead) return;
            _dead = true;
            deathFeedback.PlayFeedbacks();
            GameObject cutsceneManager = FindFirstObjectByType<CutsceneManager>().gameObject;

            if (causeOfDeath.Contains("FlashlightGuy") || causeOfDeath.Contains("LanternGuy"))
            {
                cutsceneManager.GetComponent<CutsceneManager>().deathCutsceneFrames = cutsceneManager.GetComponent<CutsceneManager>().flashlightGuyDeathFrames;
            }
            else if (causeOfDeath.Contains("Wizard"))
            {
                cutsceneManager.GetComponent<CutsceneManager>().deathCutsceneFrames = cutsceneManager.GetComponent<CutsceneManager>().wizardDeathFrames;
            }
            else if (causeOfDeath.Contains("Fireball"))
            {
                cutsceneManager.GetComponent<CutsceneManager>().deathCutsceneFrames = cutsceneManager.GetComponent<CutsceneManager>().fireballDeathFrames;
            }
            else if (causeOfDeath.Contains("Spider"))
            {
                cutsceneManager.GetComponent<CutsceneManager>().deathCutsceneFrames = cutsceneManager.GetComponent<CutsceneManager>().spiderDeathFrames;
            }
            else
            {
                cutsceneManager.GetComponent<CutsceneManager>().deathCutsceneFrames = cutsceneManager.GetComponent<CutsceneManager>().henchmanDeathFrames;
            }

            await cutsceneManager.GetComponent<CutsceneManager>().PlayGameOverCutscene();
            await AwaitableExtensions.Delay(1000);
            await TransitionController.LoadWithTransition(gameObject.scene, gameObject.scene);
        }

        public void OnLightEnter(LightDetection light)
        {
            _lights.Add(light);
        }

        public void OnLightExit(LightDetection light)
        {
            _lights.Remove(light);
        }

        public void CantMove()
        {
            moveSpeed = 0;
            canRoll = false;
            canFlip = false;
        }

        public void CanMove()
        {
            moveSpeed = previousMoveSpeed;
            canRoll = true;
            canFlip = true;
        }

        public void DisableHitboxes()
        {
            Collider2D[] colliders = GetComponentsInChildren<Collider2D>(true);
            foreach (var col in colliders)
            {
                col.enabled = false;
            }
        }
        
        public void EnableHitboxes()
        {
            Collider2D[] colliders = GetComponentsInChildren<Collider2D>(true);
            foreach (var col in colliders)
            {
                col.enabled = true;
            }
        }
    }
}
using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.InputSystem;

namespace MrCloak.Player
{
    public class collectiblePickup : MonoBehaviour
    {
        public enum ObjectType
        {
            Normal,
            PushBox,
            Dialogue,
            LockedChest,
            CheckpointHole
        }
        public ObjectType objectType;

        [Header("UI Prompt Settings")]
        public CanvasGroup promptCanvasGroup; // Assign the canvas group of the UI prompt
        public TextMeshProUGUI promptText; // Assign your TMP text field
        public string message = "[E] Pick up Note";
        public float fadeDuration = 0.5f;
        public bool pushingBox = false;

        [Header("Pickup Event")]
        public UnityEvent onPickup; // Drag functions into this in the inspector

        [Header("Release Event")]
        public UnityEvent onRelease; // Drag functions into this in the inspector

        private bool isPlayerInRange = false;
        private bool isFading = false;
        private PlayerController player;
        public string unlockedMessage = "[E] Unlock Chest";

        private void Start()
        {
            //todo: Refactor for singleton usage
            //todo: Migrate to new input system
            //todo: Player should handle interaction trigger & range filtering
            //todo: Possibly create game settings scriptable object that handles animation speeds

            GameObject gameSystems = GameObject.Find("Game Systems");
            Transform interactGroup = gameSystems.transform.Find("Canvas/Interact Group");
            promptCanvasGroup = interactGroup.GetComponent<CanvasGroup>();
            Transform promptTextTransform = interactGroup.Find("Interact Prompt");
            promptText = promptTextTransform.GetComponent<TextMeshProUGUI>();
            player = GameObject.Find("Player").GetComponent<PlayerController>();

            if (promptCanvasGroup != null)
            {
                promptCanvasGroup.alpha = 0f;
                promptCanvasGroup.gameObject.SetActive(false);
            }
        }

        private void Update()
        {
            // Debug.Log("Player in range: " + isPlayerInRange);
            if (isPlayerInRange && Keyboard.current.eKey.wasPressedThisFrame)
            {
                // Debug.Log("Picked up collectible: " + gameObject.name);
                UIFadeUtils.InstantHide(promptCanvasGroup);

                if (objectType == ObjectType.CheckpointHole && !player.hasShovel)
                {
                    return;
                }

                onPickup?.Invoke();

                if (objectType == ObjectType.PushBox)
                {
                    pushingBox = true;
                }

                if (objectType == ObjectType.Dialogue)
                {
                    isPlayerInRange = false;
                }

            }
            if (Keyboard.current.eKey.wasReleasedThisFrame && pushingBox && objectType.Equals(ObjectType.PushBox))
            {
                pushingBox = false;
                onRelease?.Invoke();
                HidePrompt();
            }
            else if (Keyboard.current.eKey.wasReleasedThisFrame && !(objectType.Equals(ObjectType.Dialogue) || objectType.Equals(ObjectType.PushBox)) && isPlayerInRange)
            {
                Debug.Log("Released box: " + gameObject.name);
                    // PlayerInRangeCheck();

                    pushingBox = false;
                    onRelease?.Invoke();
                    ShowPrompt();
            }

        }

        private void OnTriggerEnter2D(Collider2D other)
        {
            // Debug.Log("Trigger entered: " + gameObject.name);
            if (other.CompareTag("Player") && objectType.Equals(ObjectType.LockedChest)) //checks if chest can be unlocked or not
            {
                CoinType coinType = GetComponent<Chest>().coinType;
                string coinTypeStr = coinType.ToString();
                if (player.chestKeys[coinTypeStr] > 0)
                {
                    Debug.Log($"Player has {player.chestKeys[coinTypeStr]} {coinTypeStr} keys. Chest can be unlocked.");
                    onPickup = new UnityEvent();
                    onPickup.AddListener(GetComponent<Chest>().Open);
                    isPlayerInRange = true;
                    promptText.text = unlockedMessage;
                    Debug.Log("prompt text set to: " + promptText.text);
                    ShowPromptUnlockable();
                }
                else
                {
                    ShowPrompt();
                }
            }
            else if (objectType == ObjectType.CheckpointHole && !player.hasShovel) //dont show dig hole prompt if player doesnt have shovel
            {
                return;
            }
            else if (other.CompareTag("Player") && !pushingBox)
            {
                // Debug.Log("Player entered range: " + gameObject.name);
                isPlayerInRange = true;
                ShowPrompt();
            }
            
        }

        private void OnTriggerExit2D(Collider2D other)
        {
            if (other.CompareTag("Player"))
            {
                if (!pushingBox)
                {
                    // Debug.Log("Player exited range: " + gameObject.name);

                    HidePrompt();
                }
                isPlayerInRange = false;
            }
        }

        private void ShowPrompt()
        {
            if (promptCanvasGroup == null) return;

            promptCanvasGroup.gameObject.SetActive(true);
            promptText.text = message;
            StopAllCoroutines();
            StartCoroutine(UIFadeUtils.FadeCanvasGroup(promptCanvasGroup, 0f, 1f, fadeDuration));
        }

        private void ShowPromptUnlockable()
        {
            if (promptCanvasGroup == null) return;

            promptCanvasGroup.gameObject.SetActive(true);
            StopAllCoroutines();
            StartCoroutine(UIFadeUtils.FadeCanvasGroup(promptCanvasGroup, 0f, 1f, fadeDuration));
        }

        private void HidePrompt()
        {
            if (promptCanvasGroup == null) return;

            StopAllCoroutines();
            StartCoroutine(UIFadeUtils.FadeCanvasGroup(promptCanvasGroup, promptCanvasGroup.alpha, 0f, fadeDuration));
        }

        public void InstantHidePrompt()
        {
            if (promptCanvasGroup == null) return;
            UIFadeUtils.InstantHide(promptCanvasGroup);
            // Debug.Log("Instantly hiding prompt");
        }
        // private void PlayerInRangeCheck()
        // {
        //     if()
        // }
    }
}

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
            Dialogue
        }
        [SerializeField] private ObjectType objectType;

        [Header("UI Prompt Settings")]
        public CanvasGroup promptCanvasGroup; // Assign the canvas group of the UI prompt
        public TextMeshProUGUI promptText; // Assign your TMP text field
        public string message = "[E] Pick up Note";
        public float fadeDuration = 0.5f;
        public bool pushBox = false;

        [Header("Pickup Event")]
        public UnityEvent onPickup; // Drag functions into this in the inspector

        [Header("Release Event")]
        public UnityEvent onRelease; // Drag functions into this in the inspector

        private bool isPlayerInRange = false;
        private bool isFading = false;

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
                onPickup?.Invoke();

                if (objectType == ObjectType.PushBox)
                {
                    pushBox = true;
                }

                if (objectType == ObjectType.Dialogue)
                {
                    isPlayerInRange = false;
                }
            }
            if (Keyboard.current.eKey.wasReleasedThisFrame && pushBox && !objectType.Equals(ObjectType.Dialogue))
            {
                // Debug.Log("Released box: " + gameObject.name);
                onRelease?.Invoke();
                ShowPrompt();
                pushBox = false;
                isPlayerInRange = true;
            }

        }

        private void OnTriggerEnter2D(Collider2D other)
        {
            // Debug.Log("Trigger entered: " + gameObject.name);
            if (other.CompareTag("Player") && !pushBox)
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
                if (!pushBox)
                {
                    // Debug.Log("Player exited range: " + gameObject.name);
                    isPlayerInRange = false;
                    HidePrompt();
                }
            }
        }

        private void ShowPrompt()
        {
            if (promptCanvasGroup == null) return;

            promptCanvasGroup.gameObject.SetActive(true);
            promptText.text = message;
            StopAllCoroutines();
            StartCoroutine(UIFadeUtils.FadeCanvasGroup(promptCanvasGroup, 0f, 1f, fadeDuration));
            // Debug.Log("Showing prompt");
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
    }
}

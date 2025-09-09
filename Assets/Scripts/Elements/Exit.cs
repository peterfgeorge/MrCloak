using FMODUnity;
using MrCloak.Overworld;
using MrCloak.Player;
using MrCloak.Saving;
using MrCloak.Systems;
using MrCloak.Utilities.Extensions;
using TMPro;
using UnityEngine;

namespace MrCloak.Elements
{
    public class Exit : MonoBehaviour
    {
        public OverworldNode node;
        public EventReference soundEffect;

        [Header("UI Prompt Settings")]
        public CanvasGroup promptCanvasGroup; // Assign the canvas group of the UI prompt
        public TextMeshProUGUI promptText; // Assign your TMP text field
        public string message = "Find the key first!";
        public float fadeDuration = 0.5f;
        private TMP_Text moneyText;

        private void Start()
        {
            GameObject gameSystems = GameObject.Find("Game Systems");
            GameObject coinCounter = gameSystems.transform.Find("Canvas/Gameplay Group/Coins/Coin Counter").gameObject;
            moneyText = coinCounter.GetComponent<TMP_Text>();
            Transform interactGroup = gameSystems.transform.Find("Canvas/Interact Group");
            promptCanvasGroup = interactGroup.GetComponent<CanvasGroup>();
            Transform promptTextTransform = interactGroup.Find("Interact Prompt");
            promptText = promptTextTransform.GetComponent<TextMeshProUGUI>();
        }

        private void OnTriggerEnter2D(Collider2D other)
        {
            if (!other.gameObject.TryGetComponent(out PlayerController player)) return;
            if (!player.foundKey)
            {
                if (promptCanvasGroup == null) return;

                promptCanvasGroup.gameObject.SetActive(true);
                promptText.text = message;
                StopAllCoroutines();
                StartCoroutine(UIFadeUtils.FadeCanvasGroup(promptCanvasGroup, 0f, 1f, fadeDuration));
            }
            else
            {
                SaveData.Active.data.revealedNodes.Add(node);
                SaveData.Active.data.animate.Clear();
                SaveData.Active.data.animate.Add(node);
                SaveData.Active.data.currentMoneyAmount += int.Parse(moneyText.text);
                SaveSystem.instance.Save(false);

                Time.timeScale = 0f;
                CompleteLevel().DontAwait();
                if (SteamIntegration.Instance != null)
                    SteamIntegration.Instance.UnlockAchievement("PLAY_GAME");
            }
        }

        public async Awaitable CompleteLevel()
        {
            RuntimeManager.PlayOneShot(soundEffect);
            await FindFirstObjectByType<CutsceneManager>().PlayExitCutscene();
            await TransitionController.LoadWithTransition(gameObject.scene, "Overworld");
        }
        private void OnTriggerExit2D(Collider2D other)
        {
            if (promptCanvasGroup == null) return;

            StopAllCoroutines();
            StartCoroutine(UIFadeUtils.FadeCanvasGroup(promptCanvasGroup, promptCanvasGroup.alpha, 0f, fadeDuration));
        }
    }
}

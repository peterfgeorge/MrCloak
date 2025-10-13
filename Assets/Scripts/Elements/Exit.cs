using System;
using System.Linq;
using FMODUnity;
using MrCloak.Overworld;
using MrCloak.Player;
using MrCloak.Saving;
using MrCloak.Systems;
using MrCloak.Utilities.Extensions;
using Sirenix.OdinInspector;
using TMPro;
#if UNITY_EDITOR
using UnityEditor;
#endif
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

namespace MrCloak.Elements
{
    public class Exit : MonoBehaviour
    {
        public enum ExitType
        {
            Normal,
            Unlocked,
            SpecialKey
        }
        public ExitType       exitType = ExitType.Normal;
        public string         id;
        public OverworldNode  node;
        public EventReference soundEffect;

        [Header("UI Prompt Settings")]
        public CanvasGroup promptCanvasGroup; // Assign the canvas group of the UI prompt
        public TextMeshProUGUI promptText; // Assign your TMP text field
        public string message = "Find the key first!";
        public string unlockedMessage = "[E] Enter";
        public float fadeDuration = 0.5f;
        private TMP_Text moneyText;
        public string keyName = "Key";
        public bool keepPowerupsOnExit = false;
        private bool isPlayerInRange = false;
        [SerializeField] private Sprite[] exitCutsceneFrames;
        private CutsceneManager cutsceneManager;

#if UNITY_EDITOR
        [Button]
        private void OnValidate()
        {
            if (node != null && !string.IsNullOrEmpty(node.id))
            {
                id = node.id;
            }
            //id = GlobalObjectId.GetGlobalObjectIdSlow(gameObject).ToString();
        }
#endif

        [Button]
        public void PassLevel()
        {
            OnTriggerEnter2D(FindFirstObjectByType<PlayerController>().GetComponent<Collider2D>());
        }
        
        private void Start()
        {
            GameObject gameSystems = GameObject.Find("Game Systems");
            GameObject coinCounter = gameSystems.transform.Find("Canvas/Gameplay Group/Coins/Coin Counter").gameObject;
            moneyText = coinCounter.GetComponent<TMP_Text>();
            Transform interactGroup = gameSystems.transform.Find("Canvas/Interact Group");
            promptCanvasGroup = interactGroup.GetComponent<CanvasGroup>();
            Transform promptTextTransform = interactGroup.Find("Interact Prompt");
            promptText = promptTextTransform.GetComponent<TextMeshProUGUI>();
            cutsceneManager = FindFirstObjectByType<CutsceneManager>();
        }

        void Update()
        {
            if (exitType == ExitType.Unlocked || (exitType == ExitType.SpecialKey && SaveData.Active.data.permanentCollectedItems.Contains(keyName)))
            {
                if (isPlayerInRange && Keyboard.current.eKey.wasPressedThisFrame)
                {
                    OnExitSave();
                    Time.timeScale = 0f;
                    CompleteLevel().DontAwait();
                    // if (SteamIntegration.Instance != null)
                    //     SteamIntegration.Instance.UnlockAchievement("PLAY_GAME"); we shouldn't have achievements for the demo version of the game
                }
            }
        }

        private void OnTriggerEnter2D(Collider2D other)
        {
            isPlayerInRange = true;
            if (!other.gameObject.TryGetComponent(out PlayerController player)) return;
            if ((exitType == ExitType.Normal && !player.foundKey) || (exitType == ExitType.SpecialKey && !SaveData.Active.data.permanentCollectedItems.Contains(keyName)))
            {
                if (promptCanvasGroup == null) return;

                promptCanvasGroup.gameObject.SetActive(true);
                promptText.text = message;
                UIFadeUtils.Fade(this, promptCanvasGroup, 1f, fadeDuration);
            }
            else if (exitType == ExitType.Unlocked || (exitType == ExitType.SpecialKey && SaveData.Active.data.permanentCollectedItems.Contains(keyName)))
            {
                if (promptCanvasGroup == null) return;

                promptCanvasGroup.gameObject.SetActive(true);
                promptText.text = unlockedMessage;
                UIFadeUtils.Fade(this, promptCanvasGroup, 1f, fadeDuration);
            }
            else
            {
                OnExitSave();
                Time.timeScale = 0f;
                player.CantMove();
                CompleteLevel().DontAwait();
                // if (SteamIntegration.Instance != null)
                    // SteamIntegration.Instance.UnlockAchievement("PLAY_GAME");
            }
        }

        public async Awaitable CompleteLevel()
        {
            if (cutsceneManager != null && exitCutsceneFrames != null)
            {
                ChangeCutsceneImages();
            }
            RuntimeManager.PlayOneShot(soundEffect);
            await FindFirstObjectByType<CutsceneManager>().PlayExitCutscene();
            await TransitionController.LoadWithTransition(gameObject.scene, "Overworld");
        }
        private void OnTriggerExit2D(Collider2D other)
        {
            isPlayerInRange = false;

            if (promptCanvasGroup == null) return;

            UIFadeUtils.Fade(this, promptCanvasGroup, 0f, fadeDuration);
        }
        private void ChangeCutsceneImages()
        {
            for (int i = 0; i < exitCutsceneFrames.Length && i < cutsceneManager.cutsceneFrames6.Length; i++)
            {
                cutsceneManager.cutsceneFrames6[i] = exitCutsceneFrames[i];
            }
        }
        private void OnExitSave()
        {
            if(node != null)
            {
                SaveData.Active.data.revealedNodes.Add(node);
                SaveData.Active.data.animate.Clear();
                SaveData.Active.data.animate.Add(node);
            }
            SaveData.Active.data.currentMoneyAmount = int.Parse(moneyText.text);

            
            //todo: REVIEW AFTER MERGE @MARCIN
            Scene levelScene = Enumerable.Range(0, SceneManager.sceneCount)
            .Select(i => SceneManager.GetSceneAt(i))
            .FirstOrDefault(s => s.name.StartsWith("Level") && s.isLoaded);
            var currentLevel = SaveData.Active.data.levels.Find(l => l.levelName == levelScene.name);
            if (currentLevel != null)
            {
                currentLevel.UpdateLevelOnExit(currentLevel);
            }
            else
            {
                Debug.LogWarning($"OnExitSave: Could not find level data for scene '{levelScene.name}'.", this);
            }
            
            var activeSceneNode = OverworldNode.GetNodeForActiveScene();
            if(activeSceneNode != null)
                SaveData.Active.data.foundExits.TryAdd(activeSceneNode.id, id);
            
            SaveData.Active.data.currentMoneyAmount += int.Parse(moneyText.text);
            if (keepPowerupsOnExit)
                SaveData.Active.data.currentPowerUp = FindFirstObjectByType<PlayerPowerUps>().powerUpType;
            else
            {
                SaveData.Active.data.currentPowerUp = PowerUpType.None;
            }
            SaveSystem.instance.Save(false);
        }
    }
}

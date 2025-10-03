using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

namespace MrCloak.Saving
{
    [Serializable]
    public class LevelData
    {
        [Header("Level Info")]
        public string levelName;

        // [Header("Player Spawn")]
        // public Vector3 originalSpawnPoint;

        [Header("Chests")]
        public List<ChestData> chests = new();

        [Header("Checkpoints (in order)")]
        public List<CheckpointData> checkpoints = new();

        private TMP_Text moneyText;

        void Start()
        {
            GameObject gameSystems = GameObject.Find("Game Systems");
            GameObject coinCounter = gameSystems.transform.Find("Canvas/Gameplay Group/Coins/Coin Counter").gameObject;
            moneyText = coinCounter.GetComponent<TMP_Text>();
        }
        /// <summary>
        /// Registers a scene into SaveData if it isn't already present.
        /// Gathers spawn, chests, and checkpoints from the scene.
        /// </summary>
        public static void RegisterIfNeeded(Scene scene, SaveData.Data saveData)
        {Debug.Log("in hereeeeeeeeeeeeeeeeeeeee");
            if (saveData == null)  return;
            string sceneName = scene.name;

            // Already tracked?
            if (saveData.levels.Exists(l => l.levelName == sceneName))
                return;

            // --- Gather scene info ---

            // Chests
            var chestObjects = GameObject.FindObjectsByType<Chest>(FindObjectsSortMode.None);
            var chests = new List<ChestData>();
            foreach (var chest in chestObjects)
            {
                chests.Add(new ChestData
                {
                    chestName = chest.name,
                    opened = false
                });
            }

            // Checkpoints -- There won't be any checkpoints discovered when the player first loads into a level
            var checkpoints = new List<CheckpointData>();


            // --- Build new LevelData ---
            var newLevel = new LevelData
            {
                levelName = sceneName,
                // originalSpawnPoint = spawn,
                chests = chests,
                checkpoints = checkpoints
            };

            saveData.levels.Add(newLevel);
            Debug.Log($"[SaveData] Registered new level: {sceneName}");
        }

        public void AddCheckpoint(CheckpointHole checkpoint, LevelData currentLevel)
        {
            Debug.Log("adding checkpoint");

            if (currentLevel == null)
            {
                Debug.LogWarning("No LevelData found for current scene!");
                return;
            }

            currentLevel.checkpoints.Add(new CheckpointData
            {
                checkpointName = checkpoint.name,
                position = checkpoint.transform.position
            });

            // Update money text
            SaveData.Active.data.currentMoneyAmount += int.Parse(moneyText.text);

            // Save to disk
            SaveSystem.instance.Save(false);
        }

        public void UpdateChestsOnSave()
        {
            var chestObjects = GameObject.FindObjectsByType<Chest>(FindObjectsSortMode.None);
            foreach (var chest in chestObjects)
            {
                var chestData = chests.Find(c => c.chestName == chest.name);

                if (chestData != null)
                {
                    chestData.opened = true;
                }
            }
        }

        public void UpdateChestsOnLoad()
        {
            // Grab all chest objects in the scene
            var chestObjects = GameObject.FindObjectsByType<Chest>(FindObjectsSortMode.None);

            foreach (var chestData in chests)
            {
                // Find the scene chest that matches this chestData
                var chestObject = chestObjects.FirstOrDefault(c => c.name == chestData.chestName);

                if (chestObject != null)
                {
                    chestObject.opened = chestData.opened;

                    if (chestData.opened)
                    {
                        chestObject.AlreadyOpened();
                    }
                }
            }
        }

    }

    [Serializable]
    public class ChestData
    {
        public string chestName;
        public bool opened;
    }

    [Serializable]
    public class CheckpointData
    {
        public string checkpointName;
        public Vector3 position;
    }
}

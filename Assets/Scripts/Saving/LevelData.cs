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

        public bool beatenLevel = false;

        public int tempMoney = SaveData.Active.data.currentMoneyAmount;

        // [Header("Player Spawn")]
        // public Vector3 originalSpawnPoint;

        [Header("Chests")]
        public List<ChestData> chestsDiscovered = new();
        public List<ChestData> tempChestsDiscovered = new();

        [Header("Checkpoints (in order)")]
        public List<CheckpointData> checkpoints = new();

        private TMP_Text moneyText;

        void Start()
        {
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
                chestsDiscovered = chests,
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

            if (!currentLevel.checkpoints.Any(c => c.checkpointName == checkpoint.name))
            {
                currentLevel.checkpoints.Add(new CheckpointData
                {
                    checkpointName = checkpoint.name,
                    position = checkpoint.transform.position
                });
            }

            UpdateChestsOnSave(currentLevel);

            // Update money text
            GameObject gameSystems = GameObject.Find("Game Systems");
            GameObject coinCounter = gameSystems.transform.Find("Canvas/Gameplay Group/Coins/Coin Counter").gameObject;
            moneyText = coinCounter.GetComponent<TMP_Text>();
            SaveData.Active.data.currentMoneyAmount = int.Parse(moneyText.text);

            // Save to disk
            SaveSystem.instance.Save(false);
        }

        public void UpdateChestsOnSave(LevelData currentLevel)
        {
            var chestObjects = GameObject.FindObjectsByType<Chest>(FindObjectsSortMode.None);
            foreach (var chest in chestObjects)
            {
                var chestData = tempChestsDiscovered.Find(c => c.chestName == chest.name);

                if (chestData != null && chest.opened)
                {
                    Debug.Log("this chest has been opened");
                    chestData.opened = true;
                }
            }
        }

        public void UpdateOnLevelLoad(GameObject player, LevelData currentLevel)
        {
            // Grab all chest objects in the scene
            var chestObjects = GameObject.FindObjectsByType<Chest>(FindObjectsSortMode.None);

            foreach (var chestData in chestsDiscovered)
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

            if (currentLevel.checkpoints.Count > 0)
            {
                var lastCheckpoint = currentLevel.checkpoints[currentLevel.checkpoints.Count - 1];
                player.transform.position = new Vector2(lastCheckpoint.position.x, lastCheckpoint.position.y + 1.5f);
                Debug.Log("player pos updated to " + lastCheckpoint.position);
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
        public Vector2 position;
    }
}

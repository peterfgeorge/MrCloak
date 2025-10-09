using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;
using UnityEngine.Assertions.Must;
using MrCloak.Light;
using UnityEngine.Rendering.Universal;

namespace MrCloak.Saving
{
    [Serializable]
    public class LevelData
    {
        [Header("Level Info")]
        public string levelName;

        public int tempMoney = SaveData.Active.data.currentMoneyAmount;

        // [Header("Player Spawn")]
        // public Vector3 originalSpawnPoint;

        [Header("Chests")]
        public List<ChestData> chestsDiscovered = new();
        public List<ChestData> tempChestsDiscovered = new();

        [Header("Checkpoints (in order)")]
        public List<CheckpointData> checkpoints = new();

        [Header("On Off Lights")]
        public List<OnOffLightData> onOffLights = new();

        private TMP_Text moneyText;

        void Start()
        {
        }
        /// <summary>
        /// Registers a scene into SaveData if it isn't already present.
        /// Gathers spawn, chests, and checkpoints from the scene.
        /// </summary>
        public static void RegisterIfNeeded(Scene scene, SaveData.Data saveData)
        {
            if (saveData == null) return;
            string sceneName = scene.name;

            // Already tracked?
            if (saveData.levels.Exists(l => l.levelName == sceneName))
            {
                Debug.Log("Level already exists");
                return;
            }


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

            //Lights
            var onOffLightObjects = GameObject.FindObjectsByType<OnOffTorch>(FindObjectsSortMode.None);
            var lights = new List<OnOffLightData>();
            foreach (var light in onOffLightObjects)
            {
                Debug.Log("it issss working");
                lights.Add(new OnOffLightData
                {
                    lightName = light.name,
                    isOn = light.isOn
                });

                if (!light.isOn)
                {
                    light.StartDead();
                }
            }

            // Checkpoints -- There won't be any checkpoints discovered when the player first loads into a level
            var checkpoints = new List<CheckpointData>();


            // --- Build new LevelData ---
            var newLevel = new LevelData
            {
                levelName = sceneName,
                // originalSpawnPoint = spawn,
                chestsDiscovered = chests,
                tempChestsDiscovered = chests
                    .Select(c => new ChestData(c)) // use a copy constructor or manual clone
                    .ToList(),
                onOffLights = lights,
                checkpoints = checkpoints,
                tempMoney = SaveData.Active.data.currentMoneyAmount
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
                // Add in method if its the first checkpoint to be put in the list, reveal the home hole
            }

            UpdateChestsOnSave(currentLevel);

            // Update money text
            GameObject gameSystems = GameObject.Find("Game Systems");
            GameObject coinCounter = gameSystems.transform.Find("Canvas/Gameplay Group/Coins/Coin Counter").gameObject;
            moneyText = coinCounter.GetComponent<TMP_Text>();
            tempMoney = int.Parse(moneyText.text);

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
            var lightObjects = GameObject.FindObjectsByType<OnOffTorch>(FindObjectsSortMode.None);
            foreach (var light in lightObjects)
            {
                var lightData = onOffLights.Find(l => l.lightName == light.name);

                if (lightData != null && light.isOn)
                {
                    Debug.Log("this light is on");
                    lightData.isOn = true;
                }
                else
                {
                    lightData.isOn = false;
                }
            }
        }

        public void UpdateLevelOnExit(LevelData currentLevel)
        {
            var chestObjects = GameObject.FindObjectsByType<Chest>(FindObjectsSortMode.None);
            foreach (var chest in chestObjects)
            {
                var chestTempData = currentLevel.tempChestsDiscovered.Find(c => c.chestName == chest.name);
                var chestData = currentLevel.chestsDiscovered.Find(c => c.chestName == chest.name);

                if (chestData != null && chest.opened)
                {
                    Debug.Log("this chest has been opened");
                    chestTempData.opened = true;
                    chestData.opened = true;
                }
            }
            currentLevel.checkpoints = new(); // clear checkpoints list
        }

        public void UpdateOnLevelLoad(GameObject player, LevelData currentLevel)
        {
            // Grab all chest objects in the scene
            var chestObjects = GameObject.FindObjectsByType<Chest>(FindObjectsSortMode.None);

            foreach (var chestData in currentLevel.tempChestsDiscovered)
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

            var lightObjects = GameObject.FindObjectsByType<OnOffTorch>(FindObjectsSortMode.None);
            foreach (var lightData in currentLevel.onOffLights)
            {
                var lightObject = lightObjects.FirstOrDefault(l => l.name == lightData.lightName);

                if (lightObject != null && !lightObject.isOn)
                {
                    lightObject.StartDead();
                    lightData.isOn = false;
                }
            }

            if (currentLevel.checkpoints.Count > 0)
            {
                var lastCheckpoint = currentLevel.checkpoints[currentLevel.checkpoints.Count - 1];
                player.transform.position = new Vector2(lastCheckpoint.position.x, lastCheckpoint.position.y + 1.5f);
                Debug.Log("player pos updated to " + lastCheckpoint.position);
            }

            if (currentLevel != null)
            {
                GameObject gameSystems = GameObject.Find("Game Systems");
                GameObject coinCounter = gameSystems.transform.Find("Canvas/Gameplay Group/Coins/Coin Counter").gameObject;
                moneyText = coinCounter.GetComponent<TMP_Text>();
                Debug.Log("Temp Money: " + currentLevel.tempMoney.ToString());
                moneyText.text = currentLevel.tempMoney.ToString();
                coinCounter.GetComponent<CoinUI>().coinCount = currentLevel.tempMoney;
                Debug.Log("Money text: " + moneyText.text);
            }
        }

        public void UpdateOnLevelEntry(LevelData currentLevel)
        {
            if (!SaveData.Active.data.levels.Exists(l => l.levelName == currentLevel.levelName))
            {
                Debug.Log("Level doesn't exist yet");
                return;
            }
            var chestObjects = GameObject.FindObjectsByType<Chest>(FindObjectsSortMode.None); // updates chests in level to be opened if they were on a previous completed run of the level

            foreach (var chestData in currentLevel.chestsDiscovered)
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

                var chestTempDataObject = tempChestsDiscovered.FirstOrDefault(c => c.chestName == chestData.chestName);
                chestTempDataObject.opened = chestData.opened; // updates the tempchests list to the correct opened values from the permanent chests list

                var lightObjects = GameObject.FindObjectsByType<OnOffTorch>(FindObjectsSortMode.None);
                foreach (var lightData in currentLevel.onOffLights)
                {
                    var lightObject = lightObjects.FirstOrDefault(l => l.name == lightData.lightName);

                    if (lightObject != null && !lightData.isOn)
                    {
                        lightObject.StartDead();
                    }
                }
            }

            tempMoney = SaveData.Active.data.currentMoneyAmount;
            currentLevel.checkpoints = new(); // clear checkpoints list
        }

    }

    [System.Serializable]
    public class ChestData
    {
        public string chestName;
        public bool opened;

        // copy constructor
        public ChestData(ChestData other)
        {
            chestName = other.chestName;
            opened = other.opened;
        }

        public ChestData() { } // empty constructor if Unity needs it
    }

    [Serializable]
    public class CheckpointData
    {
        public string checkpointName;
        public Vector2 position;
    }

    [Serializable]
    public class OnOffLightData
    {
        public string lightName;
        public bool isOn;

        // copy constructor
        public OnOffLightData(OnOffLightData other)
        {
            lightName = other.lightName;
            isOn = other.isOn;
        }
        public OnOffLightData() { } // empty constructor if Unity needs it
    }
}

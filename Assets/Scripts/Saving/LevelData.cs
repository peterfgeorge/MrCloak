using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;
using UnityEngine.Assertions.Must;
using MrCloak.Light;
using UnityEngine.Rendering.Universal;
using UnityEngine.UIElements;
using MrCloak.Player;

namespace MrCloak.Saving
{
    [Serializable]
    public class LevelData
    {
        [Header("Level Info")]
        public string levelName;
        public bool freshEntry = true;
        public bool hasKey = false;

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
        [Header("Puzzle Data")]
        public List<PuzzleDoorData> puzzleDoors = new();
        [Header("On Off Lights")]
        public List<PuzzleBoxData> puzzleBoxes = new();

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
                // Debug.Log("Level already exists");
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
                // Debug.Log("it issss working");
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
            //Boxes
            var puzzleBoxObjects = GameObject.FindObjectsByType<PushBox>(FindObjectsSortMode.None);
            var boxes = new List<PuzzleBoxData>();
            foreach (var box in puzzleBoxObjects)
            {
                // Debug.Log("it issss working");
                boxes.Add(new PuzzleBoxData
                {
                    boxName = box.name,
                    position = box.gameObject.transform.position
                });
            }
            //Doors
            var puzzleDoorObjects = GameObject.FindObjectsByType<puzzleDoors>(FindObjectsSortMode.None);
            var doors = new List<PuzzleDoorData>();
            foreach (var door in puzzleDoorObjects)
            {
                // Debug.Log("it issss working");
                doors.Add(new PuzzleDoorData
                {
                    doorName = door.name,
                    isOpen = false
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
                tempChestsDiscovered = chests
                    .Select(c => new ChestData(c)) // use a copy constructor or manual clone
                    .ToList(),
                onOffLights = lights,
                checkpoints = checkpoints,
                puzzleDoors = doors,
                puzzleBoxes = boxes,
                tempMoney = SaveData.Active.data.currentMoneyAmount
            };

            saveData.levels.Add(newLevel);
            Debug.Log($"[SaveData] Registered new level: {sceneName}");
        }

        public void AddCheckpoint(CheckpointHole checkpoint, LevelData currentLevel)
        {
            // Debug.Log("adding checkpoint");

            if (currentLevel == null)
            {
                // Debug.LogWarning("No LevelData found for current scene!");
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

            UpdateOnSave(currentLevel);

            // Update money text
            GameObject gameSystems = GameObject.Find("Game Systems");
            GameObject coinCounter = gameSystems.transform.Find("Canvas/Gameplay Group/Coins/Coin Counter").gameObject;
            moneyText = coinCounter.GetComponent<TMP_Text>();
            tempMoney = int.Parse(moneyText.text);

            // Save to disk
            SaveSystem.instance.Save(false);
        }

        public void UpdateOnSave(LevelData currentLevel)
        {
            var chestObjects = GameObject.FindObjectsByType<Chest>(FindObjectsSortMode.None);
            foreach (var chest in chestObjects)
            {
                var chestData = tempChestsDiscovered.Find(c => c.chestName == chest.name);

                if (chestData != null && chest.opened)
                {
                    // Debug.Log("this chest has been opened");
                    chestData.opened = true;
                }
            }
            var lightObjects = GameObject.FindObjectsByType<OnOffTorch>(FindObjectsSortMode.None);
            foreach (var light in lightObjects)
            {
                var lightData = onOffLights.Find(l => l.lightName == light.name);

                if (lightData != null && light.isOn)
                {
                    // Debug.Log("this light is on");
                    lightData.isOn = true;
                }
                else
                {
                    lightData.isOn = false;
                }
            }
            var puzzleBoxObjects = GameObject.FindObjectsByType<PushBox>(FindObjectsSortMode.None);
            foreach (var box in puzzleBoxObjects)
            {
                var boxData = puzzleBoxes.Find(l => l.boxName == box.name);

                if (boxData != null)
                {
                    // Debug.Log("this light is on");
                    boxData.position = box.gameObject.transform.position;
                }
            }
            var puzzleDoorObjects = GameObject.FindObjectsByType<puzzleDoors>(FindObjectsSortMode.None);
            foreach (var door in puzzleDoorObjects)
            {
                var doorData = puzzleDoors.Find(l => l.doorName == door.name);

                if (doorData != null)
                {
                    // Debug.Log("this light is on");
                    doorData.isOpen = door.animator.GetBool("Open");
                }
            }
            GameObject player = GameObject.Find("Player");
            if (player.GetComponent<PlayerController>().foundKey == true)
            {
                currentLevel.hasKey = true;
            }
            GameObject.FindFirstObjectByType<SaveIndicator>().GetComponent<SaveIndicator>().PlaySaveIndicator();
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
                    // Debug.Log("this chest has been opened");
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

            var boxObjects = GameObject.FindObjectsByType<PushBox>(FindObjectsSortMode.None);
            foreach (var boxData in currentLevel.puzzleBoxes)
            {
                var boxObject = boxObjects.FirstOrDefault(l => l.name == boxData.boxName);

                if (boxObject != null)
                {
                    boxObject.transform.position = boxData.position;
                }
            }

            var doorObjects = GameObject.FindObjectsByType<puzzleDoors>(FindObjectsSortMode.None);
            foreach (var doorData in currentLevel.puzzleDoors)
            {
                var doorObject = doorObjects.FirstOrDefault(l => l.name == doorData.doorName);

                if (doorObject != null && doorData.isOpen)
                {
                    // Debug.Log("on level load");
                    doorObject.animator.SetBool("StartOpen", true);
                }
            }

            if (currentLevel.checkpoints.Count > 0)
            {
                var lastCheckpoint = currentLevel.checkpoints[currentLevel.checkpoints.Count - 1];
                player.transform.position = new Vector2(lastCheckpoint.position.x, lastCheckpoint.position.y + 1.5f);
                // Debug.Log("player pos updated to " + lastCheckpoint.position);
            }

            if(currentLevel.hasKey)
            {
                player.GetComponent<PlayerController>().foundKey = true;
                var key = GameObject.FindObjectsByType<KeyItem>(FindObjectsSortMode.None).FirstOrDefault(k => k.keyType == KeyItem.ObjectType.Normal);
                key.gameObject.GetComponent<KeyItem>().KeyFoundUI();
                key.gameObject.SetActive(false);
            }

            if (currentLevel != null)
            {
                GameObject gameSystems = GameObject.Find("Game Systems");
                GameObject coinCounter = gameSystems.transform.Find("Canvas/Gameplay Group/Coins/Coin Counter").gameObject;
                moneyText = coinCounter.GetComponent<TMP_Text>();
                // Debug.Log("Temp Money: " + currentLevel.tempMoney.ToString());
                moneyText.text = currentLevel.tempMoney.ToString();
                coinCounter.GetComponent<CoinUI>().coinCount = currentLevel.tempMoney;
                // Debug.Log("Money text: " + moneyText.text);
            }
        }

        public void UpdateOnLevelEntry(LevelData currentLevel)
        {
            if (!SaveData.Active.data.levels.Exists(l => l.levelName == currentLevel.levelName))
            {
                Debug.Log("Level doesn't exist yet");
                return;
            }
            currentLevel.freshEntry = false;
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
            }
            var lightObjects = GameObject.FindObjectsByType<OnOffTorch>(FindObjectsSortMode.None);
            foreach (var lightData in currentLevel.onOffLights)
            {
                var lightObject = lightObjects.FirstOrDefault(l => l.name == lightData.lightName);

                if (lightObject != null && !lightData.isOn)
                {
                    lightObject.StartDead();
                }
            }
            var boxObjects = GameObject.FindObjectsByType<PushBox>(FindObjectsSortMode.None);
            foreach (var boxData in currentLevel.puzzleBoxes)
            {
                var boxObject = boxObjects.FirstOrDefault(l => l.name == boxData.boxName);
                Debug.Log("Box Name " + boxObjects.FirstOrDefault(l => l.name == boxData.boxName));

                if (boxObject != null)
                {
                    //boxData.position = boxObject.transform.position;
                }
            }

            var doorObjects = GameObject.FindObjectsByType<puzzleDoors>(FindObjectsSortMode.None);
            foreach (var doorData in currentLevel.puzzleDoors)
            {
                var doorObject = doorObjects.FirstOrDefault(l => l.name == doorData.doorName);

                if (doorObject != null && doorObject.animator.GetBool("Open"))
                {
                    doorData.isOpen = true;
                    Debug.Log("on level entry");
                }
                else
                {
                    doorData.isOpen = false;
                }
            }

            Debug.Log($"Lights found: {lightObjects.Length}");
            Debug.Log($"Doors found: {doorObjects.Length}");
            Debug.Log($"Boxes found: {boxObjects.Length}");

            currentLevel.hasKey = false;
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
    [Serializable]
    public class PuzzleDoorData
    {
        public string doorName;
        public bool isOpen;

        // copy constructor
        public PuzzleDoorData(PuzzleDoorData other)
        {
            doorName = other.doorName;
            isOpen = other.isOpen;
        }
        public PuzzleDoorData() { } // empty constructor if Unity needs it
    }
    [Serializable]
    public class PuzzleBoxData
    {
        public string boxName;
        public Vector2 position;

        // copy constructor
        public PuzzleBoxData(PuzzleBoxData other)
        {
            boxName = other.boxName;
            position = other.position;
        }
        public PuzzleBoxData() { } // empty constructor if Unity needs it
    }
}

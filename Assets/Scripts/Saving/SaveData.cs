using System;
using System.Collections.Generic;
using Sirenix.Serialization;
using Unity.Properties;
using UnityEngine;

[assembly: GeneratePropertyBagsForAssembly]
namespace MrCloak.Saving
{
    [CreateAssetMenu]
    public class SaveData : ScriptableObject
    {
        public static SaveData Active;
        public Data data;
        public GameSettings settings = new ();

        //This is also being reset on new game, so beware
        [Serializable, GeneratePropertyBag]
        public class Data
        {
            public string lastVisitedNode;
            public List<string> revealedNodes = new();
            public List<string> animate = new();
            public bool isPlayerSavedData = true;
            [Header("Player Data")]
            public int currentMoneyAmount;
            [OdinSerialize]
            public Dictionary<string, int> playCount = new();
            public Dictionary<string, string> foundExits = new();
            public List<string> permanentCollectedItems = new List<string>();
            public List<string> oneTimeDialogues = new List<string>();
            public List<string> oneTimeCutscenes = new List<string>();
            public PowerUpType currentPowerUp = PowerUpType.None;
            [Header("Level Data")]
            public List<LevelData> levels = new();
        }
    }

    [Serializable, GeneratePropertyBag]
    public class GameSettings
    {
        public float masterVolume = 0.6f;
        public float musicVolume = 0.6f;
        public float sfxVolume = 0.6f;
        public float uiVolume = 0.6f;
    }

    [Serializable, GeneratePropertyBag]
    public struct DataWrapper
    {
        public SaveData.Data data;
        public GameSettings settings;

        public DataWrapper(SaveData.Data data, GameSettings settings)
        {
            this.data = data;
            this.settings = settings;
        }
    }
}

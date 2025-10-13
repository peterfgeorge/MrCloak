using System;
using System.Collections.Generic;
using System.Linq;
using Codice.Client.Common.TreeGrouper;
using Eflatun.SceneReference;
using MrCloak.Saving;
using MrCloak.Utilities.Extensions;
using Sirenix.OdinInspector;
using Sirenix.Serialization;
using TMPro;
using Unity.Properties;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.Serialization;

namespace MrCloak.Overworld
{
    [CreateAssetMenu, GeneratePropertyBag]
    public class OverworldNode : SerializedScriptableObject
    {
        public static readonly List<OverworldNode> AllNodes = new();

        [ReadOnly]
        public                 string              id;
        public string         title = "Unnamed level";
        public SceneReference scene;
        public int            secretCount;

        [ReadOnly]
        public List<ExitData> leadsTo = new();

        private void OnEnable()
        {
            AllNodes.Add(this);
        }

        private void OnDisable()
        {
            AllNodes.Remove(this);
        }

        private void OnValidate()
        {
#if UNITY_EDITOR
            id = UnityEditor.GlobalObjectId.GetGlobalObjectIdSlow(this).ToString();
#endif
        }
        
        public static implicit operator string(OverworldNode node)
        {
            return node.id;
        }
        
        public bool PlayerFoundAllExits() =>
            PlayerPlayedThisLevel() &&
            leadsTo.Count > 0 &&
            leadsTo.All(exit => 
                !string.IsNullOrEmpty(exit.exitId) &&
                SaveData.Active.data.revealedNodes.Contains(exit.exitId));

        public bool PlayerFoundAnyExit() =>
            PlayerPlayedThisLevel() &&
            leadsTo.Any(exit =>
                !string.IsNullOrEmpty(exit.exitId) &&
                SaveData.Active.data.revealedNodes.Contains(exit.exitId));

        public bool PlayerPlayedThisLevel() =>
            SaveData.Active.data.playCount.TryGetValue(id, out var playCount) && playCount > 0;

        public float GetExitProgress()
        {
            if (leadsTo.Count == 0) return 0f;

            int discoveredCount = leadsTo.Count(exit =>
                !string.IsNullOrEmpty(exit.exitId) &&
                SaveData.Active.data.revealedNodes.Contains(exit.exitId));

            return (float)discoveredCount / leadsTo.Count;
        }

        public string GetLevelLabel()
        {
            if (SaveData.Active == null)
            {
                if (title == "Level 1-1   First Descent")
                    Debug.Log("GetLevelLabel: SaveData.Active == null");
                return "???";
            }

            // Count how many exits from this level are revealed
            int discoveredCount = leadsTo.Count(exit =>
                !string.IsNullOrEmpty(exit.exitId) &&
                SaveData.Active.data.revealedNodes.Contains(exit.exitId));

            // Calculate total visible exits (excluding secrets, but never below discovered count)
            int totalVisible = Mathf.Max(leadsTo.Count - secretCount, discoveredCount);

            if (title == "Level 1-1   First Descent")
            {
                Debug.Log($"Level 1-1 Label → discovered={discoveredCount}, total={totalVisible}");
                foreach (var exit in leadsTo)
                {
                    Debug.Log($"Exit '{exit.exitId}' revealed={SaveData.Active.data.revealedNodes.Contains(exit.exitId)}");
                }
            }

            return $"{title}\n{discoveredCount}/{totalVisible}";
        }

        public int GetDiscoveredCount()
        {
            int discoveredCount = leadsTo.Count(exit =>
                !string.IsNullOrEmpty(exit.exitId) &&
                SaveData.Active.data.revealedNodes.Contains(exit.exitId));
            return discoveredCount;
        }

        public int GetTotalVisible(int discoveredCount)
        {
            return Mathf.Max(leadsTo.Count - secretCount, discoveredCount);
        }


        public static OverworldNode GetNodeFor(string path)
        {
            var node        = AllNodes.Find(node => node.scene.FilteredPath() == path);
            return node;
        }
        public static          OverworldNode       GetNodeForActiveScene()
        {
            var activeScene = SceneManager.GetActiveScene().FilteredPath();
            return GetNodeFor(activeScene);
        }
    }

    [Serializable]
    public struct ExitData : IEquatable<ExitData>
    {
        public string         exitId;
        public SceneReference targetScene;

        public bool Equals(ExitData other) => exitId == other.exitId;

        public override bool Equals(object obj) => obj is ExitData other && Equals(other);

        public override int GetHashCode() => HashCode.Combine(exitId);
    }
}
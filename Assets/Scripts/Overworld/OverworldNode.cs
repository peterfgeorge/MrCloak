using System;
using System.Collections.Generic;
using System.Linq;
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
        
        public bool PlayerFoundAllExits() => PlayerPlayedThisLevel() && leadsTo.Count > 0 && leadsTo.All(node => SaveData.Active.data.revealedNodes.Contains(node.targetScene.FilteredPath()));
        public bool PlayerFoundAnyExit() => PlayerPlayedThisLevel() && leadsTo.Count(node => SaveData.Active.data.revealedNodes.Contains(node.targetScene.FilteredPath())) > 0;
        public bool PlayerPlayedThisLevel() => SaveData.Active.data.playCount.TryGetValue(id, out var playCount) && playCount > 0;
        public float GetExitProgress() => (float) leadsTo.Count(node => SaveData.Active.data.revealedNodes.Contains(node.targetScene.FilteredPath())) / leadsTo.Count;

        public string GetLevelLabel()
        {
            if (SaveData.Active == null) return "???";
            var discoveredCount = leadsTo.Count(node => SaveData.Active.data.revealedNodes.Contains(node.targetScene.FilteredPath()));
            return $"{title}\n{discoveredCount}/{Mathf.Max(leadsTo.Count - secretCount, discoveredCount)}";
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
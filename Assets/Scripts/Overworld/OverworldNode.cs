using System.Collections.Generic;
using System.Linq;
using MrCloak.Saving;
using Sirenix.OdinInspector;
using TMPro;
using Unity.Properties;
using UnityEngine;

namespace MrCloak.Overworld
{
    [CreateAssetMenu, GeneratePropertyBag]
    public class OverworldNode : ScriptableObject, ISelfValidator
    {
        public string id;
        
        public string title = "Unnamed level";
        
        public string path = "Scenes/Levels/Main Area Levels/Level 1-1";

        public List<OverworldNode> leadsTo = new();

        private void OnValidate()
        {
#if UNITY_EDITOR
            id = UnityEditor.GlobalObjectId.GetGlobalObjectIdSlow(this).ToString();
#endif
        }

        public void Validate(SelfValidationResult result)
        {
#if UNITY_EDITOR
            if (UnityEditor.EditorBuildSettings.scenes.All(scene => scene.path["Assets/".Length..].Replace(".unity", "") != path))
            {
                result.AddError("Invalid scene path or isn't assigned in build settings");
                result.AddWarning(UnityEditor.EditorBuildSettings.scenes.LastOrDefault()?.path);
            }
#endif
        }
        
        public static implicit operator string(OverworldNode node)
        {
            return node.id;
        }

        public string GetLevelLabel()
        {
            if (SaveData.Active == null) return "???";
            return $"{title}\n{leadsTo.Count(node => SaveData.Active.data.revealedNodes.Contains(node))}/{leadsTo.Count}";
        }
    }
}

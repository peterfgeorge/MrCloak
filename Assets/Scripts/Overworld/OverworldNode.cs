using System;
using System.Linq;
using Sirenix.OdinInspector;
using Unity.Properties;
using UnityEngine;

namespace Overworld
{
    [CreateAssetMenu, GeneratePropertyBag]
    public class OverworldNode : ScriptableObject, ISelfValidator
    {
        public string id;
        
        public string title = "Unnamed level";
        
        public string path = "Scenes/Levels/Main Area Levels/Level 1-1";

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
    }
}

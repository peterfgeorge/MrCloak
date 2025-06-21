using System.Linq;
using Sirenix.OdinInspector;
using Unity.Properties;
using Unity.Serialization.Json;
using UnityEngine;

namespace Overworld
{
    [CreateAssetMenu, GeneratePropertyBag]
    public class OverworldNode : ScriptableObject, ISelfValidator
    {
        public string title = "Unnamed level";
        
        public string path = "Scenes/Levels/Main Area Levels/Level 1-1";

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

        [RuntimeInitializeOnLoadMethod]
        public static void Initialize()
        {
            JsonSerialization.AddGlobalAdapter(new Adapter());
        }

        public class Adapter : IJsonAdapter<OverworldNode>
        {
            public void Serialize(in JsonSerializationContext<OverworldNode> context, OverworldNode value)
            {
                if (value == null) return;
                context.Writer.WriteBeginObject();
                context.Writer.WriteKeyValue(nameof(title), value.title);
                context.Writer.WriteKeyValue(nameof(path), value.path);
                context.Writer.WriteEndObject();
            }

            public OverworldNode Deserialize(in JsonDeserializationContext<OverworldNode> context)
            {
                var instance = context.GetInstance();
                var obj = context.SerializedValue.AsObjectView();
                if (instance == null)
                    instance = CreateInstance<OverworldNode>();
                if (obj.TryGetValueAsString(nameof(title), out var newTitle))
                    instance.title = newTitle;
                if (obj.TryGetValueAsString(nameof(path), out var newPath))
                    instance.path = newPath;
                return instance;
            }
        }
    }
}

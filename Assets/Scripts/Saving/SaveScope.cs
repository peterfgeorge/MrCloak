using System;
using System.Collections.Generic;
using System.IO;
using Saving.Attributes;
using Unity.Properties;
using Unity.Serialization.Json;
using UnityEngine;
using Utilities;

namespace Saving
{
    [Serializable, GeneratePropertyBag]
    public class SaveScope
    {
        public virtual string GetSubPath(string parent) => parent;
        public event Action<IMemoryAdapter> PreSave = (_) => {};
        public event Action<IMemoryAdapter> PostLoad = (_) => {};
        public event Action PreSerialization = () => {};
        public event Action PostDeserialization = () => {};
        
        public Dictionary<string, string> Values = new ();
        
        public T Read<T>(string key, T defaultValue = default) => 
            Values.TryGetValue(key, out var json) && 
            JsonSerialization.TryFromJson<T>(json, out var value, out _) ? value : defaultValue;
        public void Write<T>(string key, T value) =>
            Values[key] = JsonSerialization.ToJson(value);

        public virtual string Serialize() => JsonSerialization.ToJson(this);
        public virtual SaveScope Deserialize(string json)
        {
            if (JsonSerialization.TryFromJson(json, out SaveScope scope, out var result))
                return scope;
            // if (!result.DidSucceed())
                // result.Throw();
            return new SaveScope();
        }

        public virtual void Save(IMemoryAdapter adapter, string path)
        {
            PreSave(adapter);
            adapter.WriteText(path, Serialize());
        }
        public virtual void Save(IMemoryAdapter adapter, params string[] paths) => Save(adapter, Path.Combine(paths));

        public virtual void Load(IMemoryAdapter adapter, string path)
        {
            Values = Deserialize(adapter.ReadText(path)).Values;
            PostLoad(adapter);
        }
        public virtual void Load(IMemoryAdapter adapter, params string[] paths) => Load(adapter, Path.Combine(paths));

        public Deregister Register<T>(Func<T> save, Action<T> load, string key, T defaultValue = default)
        {
            PreSerialization += OnPreSerialization;
            PostDeserialization += OnPostDeserialization;
            return () =>
            {
                PreSerialization -= OnPreSerialization;
                PostDeserialization -= OnPostDeserialization;
            };
            void OnPreSerialization() => Write(key, save());
            void OnPostDeserialization() => load(Read(key, defaultValue));
        }

        [Adapter]
        public class Adapter : IJsonAdapter<SaveScope>
        {
            public void Serialize(in JsonSerializationContext<SaveScope> context, SaveScope value)
            {
                value.PreSerialization();
                context.SerializeValue(value.Values);
            }

            public SaveScope Deserialize(in JsonDeserializationContext<SaveScope> context)
            {
                var instance = context.GetInstance() ?? new SaveScope();
                instance.Values = context.DeserializeValue<Dictionary<string, string>>(context.SerializedValue);
                instance.PostDeserialization();
                return instance;
            }
        }
    }
}
using System;
using BeardPhantom.RuntimeTypeCache;
using Unity.Serialization.Json;
using UnityEngine;

namespace DefaultNamespace
{
    public static class JsonSerializerLoader
    {
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSplashScreen)]
        public static void Load()
        {
            //Register in-game adapters and migrations for JSON serializer
            foreach (var type in GlobalTypeCache.GetTypesWithAttribute<AdapterAttribute>())
            {
                var instance = Activator.CreateInstance(type);
                JsonSerialization.AddGlobalAdapter((IJsonAdapter)instance);
            }
            foreach (var type in GlobalTypeCache.GetTypesWithAttribute<MigrationAttribute>())
            {
                var instance = Activator.CreateInstance(type);
                JsonSerialization.AddGlobalMigration((IJsonMigration)instance);
            }
        }
    }
}
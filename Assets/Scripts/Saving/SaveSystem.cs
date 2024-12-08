using System;
using System.Reflection;
using BeardPhantom.RuntimeTypeCache;
using Saving.Attributes;
using Unity.Serialization.Json;
using UnityEngine;
using Utilities;
using Debug = UnityEngine.Debug;

namespace Saving
{
    public static class SaveSystem
    {
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterAssembliesLoaded)]
        public static void Initialize()
        {
            var adaptersCount = 0;
            var migrationsCount = 0;
            
            foreach (var adapter in GlobalTypeCache.GetTypesWithAttribute<AdapterAttribute>())
            {
                JsonSerialization.AddGlobalAdapter(Activator.CreateInstance(adapter) as IJsonAdapter);
                adaptersCount++;
            }

            foreach (var migration in GlobalTypeCache.GetTypesWithAttribute<MigrationAttribute>())
            {
                JsonSerialization.AddGlobalMigration(Activator.CreateInstance(migration) as IJsonMigration);
                migrationsCount++;
            }            
            Debug.Log($"Registered {adaptersCount} adapters and {migrationsCount} migrations");
        }
    }
}
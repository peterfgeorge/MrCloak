using System;
using System.Collections.Generic;
using System.Linq;
using BeardPhantom.RuntimeTypeCache;
using DefaultNamespace.EventBus;
using UnityEngine;
using Utilities;

namespace DefaultNamespace
{
    public static class GameUtility
    {
        private static readonly List<Type> EventBusTypes = new ();

        [RuntimeInitializeOnLoadMethod]
        public static void Initialize()
        {
            Application.exitCancellationToken.Register(Cleanup);
            foreach (var type in GlobalTypeCache.GetTypesDerivedFrom<IEvent>())
            {
                EventBusTypes.Add(typeof(EventBus<>).MakeGenericType(type));
            }
            Debug.Log($"Found {EventBusTypes.Count} event bus types");
        }

        private static void Cleanup()
        {
            foreach (var method in EventBusTypes.Select(bus => bus.GetMethod(nameof(EventBus<IEvent>.Clear))))
            {
                method!.Invoke(null, null);
            }
            EventBusTypes.Clear();
            TransitionController.Reset();
        }
    }
}
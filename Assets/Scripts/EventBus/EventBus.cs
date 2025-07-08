using System;
using System.Collections.Generic;
using BeardPhantom.RuntimeTypeCache;
using UnityEngine;
using UnityEngine.Assertions;
using Utilities;

namespace DefaultNamespace.EventBus
{
    public static class EventBus<T> where T : IEvent
    {
        private static readonly HashSet<IEventBinding<T>> Bindings = new ();
        
        public static void Register(IEventBinding<T> binding)
        {
            var result = Bindings.Add(binding);
            Assert.IsTrue(result, "Binding already exists");
        }

        public static void Unregister(IEventBinding<T> binding)
        {
            var result = Bindings.Remove(binding);
            Assert.IsTrue(result, "Binding does not exist");
        }

        public static void Publish(T @event)
        {
            if(Bindings.Count == 0)
                Debug.LogWarning($"Publishing {@event} but there are no bindings.");
            foreach (var binding in Bindings)
            {
                binding.OnEvent?.Invoke(@event);
                binding.OnEventParameterless?.Invoke();
            }

            var baseType = typeof(T).BaseType;
            //Recurses on its own
            if (baseType != null)
            {
                try
                {
                    if (typeof(IEvent).IsAssignableFrom(baseType) && baseType != typeof(IEvent))
                    {
                        var bus = typeof(EventBus<>).MakeGenericType(baseType);
                        Assert.IsFalse(bus == null, "Could not find bus type");
                        var publish = bus.GetMethod(nameof(Publish));
                        Assert.IsFalse(publish == null, "Could not find publish method");
                        publish.Invoke(null, new object[] { @event });
                    }
                }
                catch (Exception e)
                {
                    Debug.LogException(e);
                }
            }
        }

        [Cleanup]
        public static void Clear()
        {
            Bindings.Clear();
        }
    }
}
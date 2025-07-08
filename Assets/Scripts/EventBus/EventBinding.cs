using System;
using UnityEngine;

namespace DefaultNamespace.EventBus
{
    public class EventBinding<T> : IEventBinding<T> where T : IEvent
    {
        public Action<T> OnEvent { get; set; } = _ => { };
        public Action OnEventParameterless { get; set; } = () => {};
        
        public EventBinding(Action<T> onEvent) => OnEvent = onEvent;
        public EventBinding(Action onEventParameterless) => OnEventParameterless = onEventParameterless;
        
        public static EventBinding<T> Create(Action<T> onEvent) => new EventBinding<T>(onEvent);
        public static EventBinding<T> Create(Action onEventParameterless) => new EventBinding<T>(onEventParameterless);
        
        public void Add(Action<T> onEvent) => OnEvent += onEvent;
        public void Add(Action onEventParameterless) => OnEventParameterless += onEventParameterless;
        public void Remove(Action<T> onEvent) => OnEvent -= onEvent;
        public void Remove(Action onEventParameterless) => OnEventParameterless -= onEventParameterless;

        public void Bind(MonoBehaviour behaviour)
        {
            Register();
            behaviour.destroyCancellationToken.Register(Unregister);
        }
        public void Register() => EventBus<T>.Register(this);
        public void Unregister() => EventBus<T>.Unregister(this);
    }
}
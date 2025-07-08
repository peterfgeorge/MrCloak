using System;

namespace DefaultNamespace.EventBus
{
    public interface IEventBinding<T>
    {
        public Action<T> OnEvent {get; set;}
        public Action OnEventParameterless {get; set;}
    }
}
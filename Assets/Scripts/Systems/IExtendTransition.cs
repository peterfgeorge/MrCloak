using UnityEngine;

namespace DefaultNamespace
{
    public interface IExtendTransition
    {
        public Awaitable OnInitialize();
    }
}
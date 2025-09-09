using UnityEngine;

namespace MrCloak.Systems
{
    public interface IExtendTransition
    {
        public Awaitable OnInitialize();
    }
}
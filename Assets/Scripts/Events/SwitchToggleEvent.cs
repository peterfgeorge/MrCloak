using MrCloak.EventBus;
using UnityEngine;

namespace MrCloak.Events
{
    public class SwitchToggleEvent  : IEvent
    {
        public GameObject Switch;
    }
}
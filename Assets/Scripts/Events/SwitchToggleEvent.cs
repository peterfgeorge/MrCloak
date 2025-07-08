using DefaultNamespace.EventBus;
using UnityEngine;

namespace Events
{
    public class SwitchToggleEvent  : IEvent
    {
        public GameObject Switch;
    }
}
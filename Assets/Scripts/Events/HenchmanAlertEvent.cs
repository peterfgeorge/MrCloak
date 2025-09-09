using MrCloak.EventBus;

namespace MrCloak.Events
{
    public class HenchmanAlertEvent : IEvent
    {
        private readonly float _alertRange;

        public HenchmanAlertEvent(float alertRange)
        {
            _alertRange = alertRange;
        }
    }
}
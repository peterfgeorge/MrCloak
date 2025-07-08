using DefaultNamespace.EventBus;

namespace DefaultNamespace.Enemies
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
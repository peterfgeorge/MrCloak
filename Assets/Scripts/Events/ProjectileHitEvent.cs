using DefaultNamespace.EventBus;

namespace Events
{
    public class ProjectileHitEvent : IEvent
    {
        public readonly float _alertRange;

        public ProjectileHitEvent(float alertRange)
        {
            _alertRange = alertRange;
        }
    }
}
using DefaultNamespace.EventBus;

namespace Events
{
    public class FireballHitEvent : ProjectileHitEvent
    {
        public FireballHitEvent(float alertRange) : base(alertRange)
        {
            
        }
    }
}
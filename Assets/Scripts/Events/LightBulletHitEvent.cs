using DefaultNamespace.EventBus;

namespace Events
{
    public class LightBulletHitEvent : ProjectileHitEvent
    {
        public LightBulletHitEvent(float alertRange) : base(alertRange)
        {
            
        }
    }
}
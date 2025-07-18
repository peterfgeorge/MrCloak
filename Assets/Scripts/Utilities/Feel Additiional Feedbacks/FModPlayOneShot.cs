using FMODUnity;
using MoreMountains.Feedbacks;
using UnityEngine;

namespace MrCloak.Utilities.Feel_Additiional_Feedbacks
{
    [AddComponentMenu("")]
    [FeedbackPath("FMOD/Event")]
    // ReSharper disable once RequiredBaseTypesIsNotInherited
    public class FModPlayOneShot : MMF_Feedback
    {
        [MMFInspectorGroup("Event Play One Shot", true, 41)]
        public EventReference Event;
        protected override void CustomPlayFeedback(Vector3 position, float feedbacksIntensity = 1)
        {
            RuntimeManager.PlayOneShot(Event, position);
        }
    }
}

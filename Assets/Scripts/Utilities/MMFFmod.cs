using FMODUnity;
using MoreMountains.Feedbacks;
using UnityEngine;

namespace Utilities
{
    [AddComponentMenu("")]
    [FeedbackPath("FMOD/Event")]
    public class MMFFmod : MMF_Feedback
    {
        [MMFInspectorGroup("Event Play One Shot", true, 41)]
        public EventReference evt;
        protected override void CustomPlayFeedback(Vector3 position, float feedbacksIntensity = 1)
        {
            RuntimeManager.PlayOneShot(evt, position);
        }
    }
}

using FMODUnity;
using MoreMountains.Feedbacks;
using UnityEngine;
using UnityEngine.Scripting.APIUpdating;
using EventReference = FMODUnity.EventReference;

namespace MoreMountains.Feedbacks
{
    [AddComponentMenu("")]
    [MovedFrom(false, null, "MoreMountains.Feedbacks")]
    [FeedbackPath("FMOD/Event")]
    // ReSharper disable once RequiredBaseTypesIsNotInherited
    public class MMF_FMod : MMF_Feedback
    {
        [MMFInspectorGroup("Event Play One Shot", true, 41)]
        public EventReference Event;
        protected override void CustomPlayFeedback(Vector3 position, float feedbacksIntensity = 1)
        {
            RuntimeManager.PlayOneShot(Event, position);
        }
    }
}

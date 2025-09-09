using FMODUnity;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace MrCloak.UI
{
    public class ExtendedButton : Button
    {
        public EventReference selectSfx;

        public override void OnSelect(BaseEventData eventData)
        {
            RuntimeManager.PlayOneShot(selectSfx);
            base.OnSelect(eventData);
        }
    }
}

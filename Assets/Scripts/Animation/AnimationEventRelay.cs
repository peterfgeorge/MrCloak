using MrCloak.Player;
using UnityEngine;

namespace MrCloak.Animation
{
    public class AnimationEventRelay : MonoBehaviour
    {
        public void CallEndRoll()
        {
            GetComponentInParent<PlayerController>()?.EndRoll();
        }
    }
}

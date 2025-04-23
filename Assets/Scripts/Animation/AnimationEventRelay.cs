using UnityEngine;

public class AnimationEventRelay : MonoBehaviour
{
    public void CallEndRoll()
    {
        GetComponentInParent<PlayerController>()?.EndRoll();
    }
}

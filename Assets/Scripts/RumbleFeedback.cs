using UnityEngine;
using MoreMountains.Feedbacks;


public class RumbleFeedback : MonoBehaviour
{
    private MMF_Player rumbleFeedback;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        rumbleFeedback = GameObject.Find("DoorFeedback").GetComponent<MMF_Player>();
    }

    public void PlayRumble()
    {
        if (rumbleFeedback)
            rumbleFeedback.PlayFeedbacks();
    }
}

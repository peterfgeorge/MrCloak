using System;
using MoreMountains.Feedbacks;
using UnityEngine;

public class KeyItem : MonoBehaviour
{
    public MMF_Player keyPickupFeedback;
    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.gameObject.TryGetComponent(out PlayerController player))
        {
            player.foundKey = true;
            
            keyPickupFeedback.transform.SetParent(null);
            keyPickupFeedback.PlayFeedbacks();
            
            Destroy(gameObject);
        }
    }
}

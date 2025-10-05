using MoreMountains.Feedbacks;
using MrCloak.Player;
using UnityEngine;

namespace MrCloak
{
    public class ShovelItem : MonoBehaviour
    {
        public MMF_Player shovelPickupFeedback;
        private void OnTriggerEnter2D(Collider2D other)
        {
            if (other.gameObject.TryGetComponent(out PlayerController player))
            {
                {
                    player.hasShovel = true;
                    ShovelAcquiredUI();
                }
                
                // shovelPickupFeedback.transform.SetParent(null);
                // shovelPickupFeedback.PlayFeedbacks();

                Destroy(gameObject);
            }
        }

        private void ShovelAcquiredUI()
        {
            Debug.Log("Key found! Updating UI...");
            GameObject gameplayGroup = GameObject.Find("Gameplay Group");
            gameplayGroup.GetComponentInChildren<ShovelUI>()?.ShovelAcquired();
        }
    }
}

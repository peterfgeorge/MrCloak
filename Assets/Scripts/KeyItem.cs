using MoreMountains.Feedbacks;
using MrCloak.Player;
using UnityEngine;

namespace MrCloak
{
    public class KeyItem : MonoBehaviour
    {
        public enum ObjectType
        {
            Normal,
            Gold,
            Silver,
            Bronze,
            Special
        }
        public MMF_Player keyPickupFeedback;
        public ObjectType keyType = ObjectType.Normal;
        private void OnTriggerEnter2D(Collider2D other)
        {
            if (other.gameObject.TryGetComponent(out PlayerController player))
            {
                if (keyType != ObjectType.Normal)
                {
                    if (player.chestKeys.ContainsKey(keyType.ToString()))
                    {
                        player.chestKeys[keyType.ToString()]++;
                    }
                    else
                    {
                        player.chestKeys[keyType.ToString()] = 1;
                    }
                    Debug.Log($"Picked up a {keyType} key! Total: {player.chestKeys[keyType.ToString()]}");
                }
                else
                {
                    player.foundKey = true;
                    KeyFoundUI();
                }
                
                keyPickupFeedback.transform.SetParent(null);
                keyPickupFeedback.PlayFeedbacks();

                Destroy(gameObject);
            }
        }

        private void KeyFoundUI()
        {
            Debug.Log("Key found! Updating UI...");
            GameObject gameplayGroup = GameObject.Find("Gameplay Group");
            gameplayGroup.GetComponentInChildren<KeyUI>()?.KeyFound();
        }
    }
}

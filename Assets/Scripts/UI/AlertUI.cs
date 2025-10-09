using MrCloak.Player;
using Sirenix.OdinInspector;
using UnityEngine;
using UnityEngine.UI;

namespace MrCloak.UI
{
    public class AlertUI : MonoBehaviour
    {
        [Required]
        public PlayerController player;
        public Image fill;
        public Animator alert;

        private void OnValidate()
        {
            player ??= FindFirstObjectByType<PlayerController>();
        }

        private void Update()
        {
            var lightTimer = player.lightTimer;
            fill.fillAmount = lightTimer / .75f;
            // alert.Play(lightTimer > .75f ? "Alert Appear" : "Alert Disappear");
        }
    }
}

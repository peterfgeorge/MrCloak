using System;
using Sirenix.OdinInspector;
using UnityEngine;
using UnityEngine.UI;

namespace UI
{
    public class AlertUI : MonoBehaviour
    {
        [Required]
        public PlayerController player;
        public Image fill;
        public Animator alert;

        private void Update()
        {
            var lightTimer = player.lightTimer;
            fill.fillAmount = lightTimer / 1.5f;
            alert.Play(lightTimer > 1.5f ? "Alert Appear" : "Alert Disappear");
        }
    }
}

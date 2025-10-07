using MrCloak.EventBus;
using MrCloak.Events;
using MrCloak.Overworld;
using MrCloak.Saving;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace MrCloak.UI
{
    [DefaultExecutionOrder(200)]
    public class DiscoveryPercentage : MonoBehaviour
    {
        public TMP_Text label;
        public Image    image;

        public void Awake()
        {
            EventBinding<SaveDataLoadedEvent>.Create(OnLoaded).Bind(this);
            if (SaveData.Active != null)
                OnLoaded();
        }

        private void OnLoaded()
        {
            var discoveryPercent = (float)SaveData.Active.data.revealedNodes.Count / Mathf.Max(OverworldUINode.allNodes.Count, 1);
            label.text = $"{discoveryPercent:P0}";
            image.fillAmount = discoveryPercent;
        }
    }
}
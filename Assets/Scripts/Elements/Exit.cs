using System;
using Overworld;
using Saving;
using UnityEngine;

namespace DefaultNamespace.Elements
{
    public class Exit : MonoBehaviour
    {
        public OverworldNode node;
        
        private void OnTriggerEnter2D(Collider2D other)
        {
            if (!other.gameObject.TryGetComponent(out PlayerController player)) return;
            if (!player.foundKey) return;
            SaveData.Active.Modify(data =>
            {
                data.revealedNodes.Add(node);
                data.animate.Clear();
                data.animate.Add(node);
                return data;
            });
            Time.timeScale = 0f;
            FindFirstObjectByType<CutsceneManager>().TriggerExitCutscene(() =>
            {
                TransitionController.LoadWithTransition(gameObject.scene, "Overworld");
            });
        }
    }
}

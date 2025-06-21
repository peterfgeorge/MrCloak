using System;
using FMODUnity;
using Overworld;
using Saving;
using UnityEngine;
using Utilities;

namespace DefaultNamespace.Elements
{
    public class Exit : MonoBehaviour
    {
        public OverworldNode node;
        public EventReference soundEffect;
        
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
            SaveSystem.instance.Save();

            Time.timeScale = 0f;
            CompleteLevel().DontAwait();
        }

        public async Awaitable CompleteLevel()
        {
            RuntimeManager.PlayOneShot(soundEffect);
            await FindFirstObjectByType<CutsceneManager>().PlayExitCutscene();
            await TransitionController.LoadWithTransition(gameObject.scene, "Overworld");
        }
    }
}

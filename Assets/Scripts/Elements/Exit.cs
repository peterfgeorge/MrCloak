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
            SaveData.Active.data.revealedNodes.Add(node);
            SaveData.Active.data.animate.Clear();
            SaveData.Active.data.animate.Add(node);
            SaveSystem.instance.Save(false);

            Time.timeScale = 0f;
            CompleteLevel().DontAwait();
            if(SteamIntegration.Instance != null)
                SteamIntegration.Instance.UnlockAchievement("PLAY_GAME");
        }

        public async Awaitable CompleteLevel()
        {
            RuntimeManager.PlayOneShot(soundEffect);
            await FindFirstObjectByType<CutsceneManager>().PlayExitCutscene();
            await TransitionController.LoadWithTransition(gameObject.scene, "Overworld");
        }
    }
}

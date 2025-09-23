using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using MrCloak.EventBus;
using MrCloak.Events;
using MrCloak.Saving;
using MrCloak.Utilities.Extensions;
using UnityEngine;

namespace MrCloak.Overworld
{
    public class OverworldController : MonoBehaviour
    {
        public  List<OverworldUINode> nodes = new ();
        public  OverworldPlayer       player;
        private Coroutine             _revealCoroutine;
        
        private OverworldUINode[] Revealed => nodes.Where(node => SaveData.Active.data.revealedNodes.Contains(node.node)).ToArray();
        private OverworldUINode[] Animated => nodes.Where(node => SaveData.Active.data.animate.Contains(node.node)).ToArray();
        
        private void Awake()
        {
            Time.timeScale = 1f;
            nodes          = GetComponentsInChildren<OverworldUINode>().ToList();
            if(SaveData.Active != null)
                PlayAnimation();
            EventBinding<SaveDataLoadedEvent>.Create(PlayAnimation).Bind(this);
        }
        
        private void PlayAnimation()
        {
            var revealedNotAnimated = Revealed;
            foreach (var node in nodes)
            {
                node.discovered = revealedNotAnimated.Contains(node);
                if (!Animated.Contains(node))
                    node.UpdateDiscovered(node.discovered);
                else
                    node.UpdateDiscovered(false);
            }

            if(_revealCoroutine != null)
                StopCoroutine(_revealCoroutine);
            _revealCoroutine = StartCoroutine(RevealCoroutine());
        }

        private IEnumerator RevealCoroutine()
        {
            player.enabled = false;
            if(Animated.Any())
                yield return new WaitForSeconds(1.0f);
            foreach (var node in Animated)
            {
                yield return null;
                player.FocusOn(node.transform);
                yield return new WaitForSeconds(1.0f);
                node.gameObject.SetActive(true);
                node.Select();

                for (var i = node.lights.Count - 1; i >= 0; i--)
                {
                    var instruction = node.lights[i];
                    instruction.light.SetActive(true);
                    yield return new WaitForSeconds(instruction.time);
                }
                node.UpdateDiscovered(true);

                yield return new WaitForSeconds(2.5f);
                node.Blur();
            }
            player.FocusOnPlayer();
            player.enabled = true;
        }
    }
}

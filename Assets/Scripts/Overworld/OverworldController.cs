using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using DefaultNamespace;
using Saving;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;
using Utilities;

namespace Overworld
{
    public class OverworldController : MonoBehaviour
    {
        public List<OverworldUINode> nodes = new ();

        private async Awaitable Start()
        {
            Time.timeScale = 1f;
            nodes = GetComponentsInChildren<OverworldUINode>().ToList();
            await Awaitable.NextFrameAsync();

            PlayAnimation();
        }
        
        private void PlayAnimation()
        {
            var shownNodes = nodes.Where(node => SaveData.Active.data.revealedNodes.Contains(node.node)).ToArray();
            
            foreach (var node in nodes)
            {
                node.gameObject.SetActive(shownNodes.Contains(node));
            }

            StartCoroutine(RevealCoroutine());
        }

        private IEnumerator RevealCoroutine()
        {
            var animatedNodes = nodes.Where(node => SaveData.Active.data.animate.Contains(node.node)).ToArray();

            foreach (var node in animatedNodes)
            {
                node.gameObject.SetActive(true);
            }

            yield break;
        }
    }
}

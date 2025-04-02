using System;
using System.Collections.Generic;
using System.Linq;
using Saving;
using UnityEngine;

namespace Overworld
{
    [RequireComponent(typeof(Animator))]
    public class OverworldController : MonoBehaviour
    {
        public List<OverworldUINode> nodes = new ();
        private Animator _animator;

        private void Awake()
        {
            _animator = GetComponent<Animator>();
            // _animator.speed = 0;
        }

        private async Awaitable Start()
        {
            nodes = GetComponentsInChildren<OverworldUINode>().ToList();
            await Awaitable.NextFrameAsync();
            
            foreach (var unrevealedNodes in nodes.Where(node => !SaveData.Active.data.revealedNodes.Contains(node.node)))
            {
                unrevealedNodes.gameObject.name = $"{unrevealedNodes.gameObject.name} (hidden)";
            }
            _animator.Rebind();
            _animator.Play("Reveal");
        }
    }
}

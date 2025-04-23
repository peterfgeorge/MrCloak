using System;
using System.Collections.Generic;
using System.Linq;
using Saving;
using UnityEngine;
using UnityEngine.UI;

namespace Overworld
{
    [RequireComponent(typeof(Animator))]
    public class OverworldController : MonoBehaviour
    {
        public List<OverworldUINode> nodes = new ();
        public Transform cursor;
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
            foreach (var unrevealedNodes in nodes.Where(node => !SaveData.Active.data.revealedNodes.Contains(node.node)))
            {
                unrevealedNodes.gameObject.name = $"{unrevealedNodes.gameObject.name} (ignored)";
            }
            _animator.Rebind();
            _animator.Play("Reveal");
        }
    }
}

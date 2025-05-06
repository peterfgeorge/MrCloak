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
        public OverworldUINode home;
        public OverworldUINode selected;
        public List<OverworldUINode> nodes = new ();
        public Transform cursor;
        public bool testMode = true;
        public OverworldNode testNode;

        public InputActionReference move;
        public InputActionReference confirm;
        
        private Animator _animator;
        private GameObject _copy;
        
        private void Awake()
        {
            _animator = GetComponent<Animator>();
        }

        private async Awaitable Start()
        {
            nodes = GetComponentsInChildren<OverworldUINode>().ToList();
            await Awaitable.NextFrameAsync();

            PlayAnimation();
            PlaceCursor();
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
                // _animator.Play(node.animationStateName);
                // _animator.speed = 1;
                // yield return new WaitForSeconds(_animator.GetCurrentAnimatorStateInfo(0).length);
            }

            yield break;
        }

        private void PlaceCursor()
        {
            if (selected == null)
            {
                var match = nodes.FirstOrDefault(node => node.node == SaveData.Active.data.lastVisitedNode) ?? home;
                if (match != null)
                    selected = match;
            }else if (!SaveData.Active.data.revealedNodes.Contains(selected.node))
            {
                selected = home;
            }

            cursor.position = selected.cursorPlacement;
        }

        private void Update()
        {
            if (testMode && Keyboard.current.spaceKey.wasPressedThisFrame)
            {
                SaveData.Active.Modify(data =>
                {
                    if (data.revealedNodes.Contains(testNode))
                    {
                        data.revealedNodes.Remove(testNode);
                        data.animate.Remove(testNode);
                    }
                    else
                    {
                        data.revealedNodes.Add(testNode);
                        data.animate.Add(testNode);
                    }

                    return data;
                });
                PlayAnimation();
            }

            if (selected != null && move.action.WasPerformedThisFrame())
            {
                var vector = move.action.ReadValue<Vector2>();
                switch (vector.ToDirection())
                {
                    case Direction.North:
                        TrySelect(selected.up);
                        break;
                    case Direction.East:
                        TrySelect(selected.right);
                        break;
                    case Direction.South:
                        TrySelect(selected.down);
                        break;
                    case Direction.West:
                        TrySelect(selected.left);
                        break;
                }
            }

            if (selected != null && confirm.action.WasPerformedThisFrame())
            {
                TransitionController.LoadWithTransition(gameObject.scene, selected.scene);
            }
        }

        private void TrySelect(OverworldUINode newSelected)
        {
            if (newSelected == null || !SaveData.Active.data.revealedNodes.Contains(newSelected.node)) return;
            selected = newSelected;
            PlaceCursor();
        }
    }
}

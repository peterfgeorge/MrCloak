using System;
using System.Collections.Generic;
using Sirenix.OdinInspector;
using UnityEngine;
using Utilities;

namespace Overworld
{
    [ExecuteAlways]
    public class OverworldUINode : MonoBehaviour
    {
        [Required]
        public OverworldNode node;

        public AssetReferenceScene scene;
        public GameObject selectedGraphic;

        public static List<OverworldUINode> allNodes = new ();

        private void OnEnable()
        {
            allNodes.Add(this);
        }

        private void OnDisable()
        {
            allNodes.Remove(this);
        }

        private void OnTriggerEnter2D(Collider2D other)
        {
            if (!Application.isPlaying) return;
            if (other.gameObject.TryGetComponent(out OverworldPlayer overworldPlayer))
            {
                overworldPlayer.SetNode(this);
            }
        }

        private void OnTriggerExit2D(Collider2D other)
        {
            if (!Application.isPlaying) return;
            if (other.gameObject.TryGetComponent(out OverworldPlayer overworldPlayer))
            {
                overworldPlayer.SetNode(null);
            }
        }

        public void Select()
        {
            if (!Application.isPlaying) return;
            selectedGraphic.SetActive(true);
        }
        
        public void Blur()
        {
            if (!Application.isPlaying) return;
            selectedGraphic.SetActive(false);
        }
    }
}

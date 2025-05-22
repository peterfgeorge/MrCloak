using System;
using Sirenix.OdinInspector;
using UnityEngine;
using UnityEngine.AddressableAssets;
using Utilities;

namespace Overworld
{
    public class OverworldUINode : MonoBehaviour
    {
        [Required]
        public OverworldNode node;

        public AssetReferenceScene scene;
        public GameObject selectedGraphic;

        private void OnTriggerEnter2D(Collider2D other)
        {
            if (other.gameObject.TryGetComponent(out OverworldPlayer overworldPlayer))
            {
                overworldPlayer.SetNode(this);
            }
        }

        private void OnTriggerExit2D(Collider2D other)
        {
            if (other.gameObject.TryGetComponent(out OverworldPlayer overworldPlayer))
            {
                overworldPlayer.SetNode(null);
            }
        }

        public void Select()
        {
            selectedGraphic.SetActive(true);
        }
        
        public void Blur()
        {
            selectedGraphic.SetActive(false);
        }
    }
}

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
        public Vector2 cursorPlacement;
        
        public OverworldUINode up;
        public OverworldUINode right;
        public OverworldUINode down;
        public OverworldUINode left;

        public AssetReferenceScene scene;

        public string animationStateName;

        [Button]
        private void SetCursorToCenter()
        {
            cursorPlacement = GetComponent<Renderer>().bounds.center;
        }

        private void OnDrawGizmosSelected()
        {
            Gizmos.color = Color.red;
            Gizmos.DrawSphere(cursorPlacement, 0.2f);
        }
    }
}

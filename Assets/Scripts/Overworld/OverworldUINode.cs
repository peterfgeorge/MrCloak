using Sirenix.OdinInspector;
using UnityEngine;

namespace Overworld
{
    public class OverworldUINode : MonoBehaviour
    {
        [Required]
        public OverworldNode node;
        
        public OverworldUINode up;
        public OverworldUINode right;
        public OverworldUINode down;
        public OverworldUINode left;
    }
}

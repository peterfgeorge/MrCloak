using UnityEngine;

namespace MrCloak.Utilities.Types
{
    [ExecuteAlways]
    public class SpriteReflection : MonoBehaviour
    {
        public SpriteRenderer source;
        public SpriteRenderer target;
    
        void Update()
        {
            if (source == null || target == null) return;
            target.sprite = source.sprite;
            target.flipX = source.flipX;
            target.flipY = source.flipY;
            target.color = source.color;
        }
    }
}

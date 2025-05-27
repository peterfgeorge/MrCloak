using UnityEngine;

namespace DefaultNamespace.Elements
{
    [CreateAssetMenu]
    public class Note : ScriptableObject
    {
        [TextArea(20, 150)]
        public string noteText;
    }
}

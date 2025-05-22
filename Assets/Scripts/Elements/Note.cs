using UnityEngine;

namespace DefaultNamespace.Elements
{
    [CreateAssetMenu]
    public class Note : ScriptableObject
    {
        [TextArea]
        public string noteText;
    }
}

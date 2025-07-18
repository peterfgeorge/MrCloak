using UnityEngine;

namespace MrCloak.Elements
{
    [CreateAssetMenu]
    public class Note : ScriptableObject
    {
        [TextArea(20, 150)]
        public string noteText;
    }
}

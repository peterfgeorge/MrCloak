using System;
using Overworld;
using Unity.Properties;
using UnityEngine;

namespace Saving
{
    [CreateAssetMenu]
    public class SaveData : ScriptableObject
    {
        public static SaveData Active;
        public Data data;
        
        //This is actually saved
        [Serializable, GeneratePropertyBag]
        public struct Data
        {
            public OverworldNode lastVisitedNode;
            public OverworldNode[] revealedNodes;
            public OverworldNode[] animate;
        }
    }
}

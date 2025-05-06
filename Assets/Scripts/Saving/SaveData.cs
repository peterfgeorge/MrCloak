using System;
using System.Collections.Generic;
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
            public List<OverworldNode> revealedNodes;
            public List<OverworldNode> animate;
        }

        public void Modify(Func<Data, Data> process) => data = process(data);
    }
}

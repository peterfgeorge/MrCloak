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
        public class Data
        {
            public OverworldNode lastVisitedNode;
            public List<OverworldNode> revealedNodes = new ();
            public List<OverworldNode> animate = new ();
        }

        public void Modify(Func<Data, Data> process) => data = process(data);
    }
}

using System;
using System.Collections.Generic;
using Overworld;
using Unity.Properties;
using UnityEngine;

[assembly: GeneratePropertyBagsForAssembly]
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
            public string lastVisitedNode;
            public List<string> revealedNodes = new ();
            public List<string> animate = new ();
        }

        public void Modify(Func<Data, Data> process) => data = process(data);
    }
}

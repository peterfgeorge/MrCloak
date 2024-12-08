using Cysharp.Threading.Tasks;
using UnityEngine;

namespace DefaultNamespace.World_Generation
{
    public class WorldGen : MonoBehaviour
    {
        public UniTask Generate(int seed, WorldGenParameters parameters)
        {
            return UniTask.CompletedTask;
        }
    }

    public struct WorldGenParameters
    {
        // public 
    }
}
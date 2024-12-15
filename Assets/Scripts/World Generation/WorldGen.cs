using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Cysharp.Threading.Tasks;
using InsaneScatterbrain.MapGraph;
using InsaneScatterbrain.ScriptGraph;
using UnityEditor;
using UnityEngine;
using UnityEngine.Experimental.Rendering;
using UnityEngine.Tilemaps;
using Utilities;
using World_Generation;
using Random = UnityEngine.Random;

namespace DefaultNamespace.World_Generation
{
    public class WorldGen : MonoBehaviour, IExtendTransition
    {
        public int seed = 3;
        public int level = 3;
        
        public PlayerController player;
        public GameObject door;
        public GameObject key;
        [SerializeField] private Tilemap tilemap;
        
        private bool _initialized;
        private TileData _tileData;

        private const int MinDivision = 1;
        private const int DivisionScaling = 2;
        private static readonly Vector2Int MinSize = new(30, 30);
        private static readonly Vector2 SizeScaling = new(5, 5);

        public static bool ShouldLoadSave;
        private ScriptGraphRunner _runner;

        public async UniTask OnInitialize()
        {
            await UniTask.SwitchToMainThread();
            _initialized = true;
            
            _runner = GetComponent<ScriptGraphRunner>();

            if (ShouldLoadSave)
            {
                await LoadWorld();
            }
            else
            {
                await GenerateWorld();
            }
        }

        private async UniTask LoadWorld()
        {
            
        }

        private async UniTask GenerateWorld()
        {
            var tcs = new UniTaskCompletionSource();
            Random.InitState(seed);
            _runner.SetStaticSeed(seed);
            _runner.SetIsSeedRandom(false);
            _runner.SetIn("Min Divisions", MinDivision + Mathf.FloorToInt(DivisionScaling * Mathf.Log(level, 2)));
            _runner.SetIn("Size", MinSize + Vector2Int.RoundToInt(SizeScaling * Mathf.Log(level, 2)));
            _runner.OnProcessed += Tcs;
            _runner.Run();
            await tcs.Task;
            _runner.OnProcessed -= Tcs;
            var rooms = new List<RectInt>(_runner.LatestResult["Rooms"] as RectInt[] ?? Array.Empty<RectInt>());
            
            var playerRoomIndex = Random.Range(0, rooms.Count);
            var playerRoom = rooms[playerRoomIndex];
            rooms.RemoveAt(playerRoomIndex);
            
            var keyRoomIndex = Random.Range(0, rooms.Count);
            var keyRoom = rooms[keyRoomIndex];
            rooms.RemoveAt(keyRoomIndex);
            
            var exitRoomIndex = Random.Range(0, rooms.Count);
            var exitRoom = rooms[exitRoomIndex];
            rooms.RemoveAt(exitRoomIndex);

            player.transform.position = ToWorld(playerRoom.center);
            key.transform.position = ToWorld(keyRoom.center);

            var doorSourcePos = ToWorld(exitRoom.center);
            
            GetComponentInChildren<CompositeCollider2D>().GenerateGeometry();
            var hit = Physics2D.Raycast(doorSourcePos, Vector2.up, 99, LayerMask.GetMask("Walls"));
            door.transform.position = hit ? hit.point + Vector2.up : doorSourcePos;
            
            return;
            void Tcs(IReadOnlyDictionary<string, object> obj) => tcs.TrySetResult();
        }

        private Vector3 ToWorld(Vector2 input) => input * 6;

        private static Vector3Int ToVector3(Vector2Int vector2Int)
        {
            return new Vector3Int(vector2Int.x, vector2Int.y, 0);
        }

        private void OnEnable()
        {
            if (_initialized) return;
            OnInitialize().Forget();
        }

        private void OnDisable()
        {
            
        }
    }
}
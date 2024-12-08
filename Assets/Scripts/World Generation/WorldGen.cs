using System;
using System.Collections.Generic;
using System.Linq;
using Cysharp.Threading.Tasks;
using UnityEngine;
using UnityEngine.Tilemaps;
using Random = UnityEngine.Random;

namespace DefaultNamespace.World_Generation
{
    public class WorldGen : MonoBehaviour
    {
        public int seed = 3;
        public Tilemap tilemap;
        public List<DungeonRoom> rooms = new();
        private TileBase[] _tiles = Array.Empty<TileBase>();
        private TileBase[] _roomTiles = Array.Empty<TileBase>();

        private void OnEnable()
        {
            Generate(seed, new WorldGenParameters()
            {
                roomCountMin = 5, 
                roomCountMax = 15
            }).Forget();
        }

        private void OnDisable()
        {
            tilemap.ClearAllTiles();
        }

        public async UniTask Generate(int seed, WorldGenParameters parameters)
        {
            Random.InitState(seed);
            var roomCount = Random.Range(parameters.roomCountMin, parameters.roomCountMax);
            
            for (var i = 0; i < roomCount; i++)
            {
                var room = rooms[Random.Range(0, rooms.Count)];
                SpawnRoom(room);
            }
        }

        private void SpawnRoom(DungeonRoom room, int depth = 0)
        {
            if (depth > 20) return;
            var bounds = room.tilemap.cellBounds;
            var cellBounds = tilemap.cellBounds;
            
            if(bounds.size.y * bounds.size.x > _roomTiles.Length)
                Array.Resize(ref _roomTiles, bounds.size.y * bounds.size.x);
            
            room.tilemap.GetTilesBlockNonAlloc(bounds, _roomTiles);

            bounds.position = new Vector3Int(
                Random.Range(cellBounds.xMin - bounds.size.x,
                    cellBounds.xMax + bounds.size.x),
                Random.Range(cellBounds.yMin - bounds.size.y,
                    cellBounds.yMax + bounds.size.y), 0);
            
            if(bounds.size.y * bounds.size.x > _tiles.Length)
                Array.Resize(ref _tiles, bounds.size.y * bounds.size.x);
                
            var tileCount = tilemap.GetTilesBlockNonAlloc(bounds, _tiles);
            var occupied = _tiles.Take(tileCount).Any(tile => tile != null);
            if (occupied)
            {
                SpawnRoom(room, depth + 1);
                return;
            }

            tilemap.SetTilesBlock(bounds, _roomTiles);
        }

        private Vector3Int ToInt(Vector3 vector)
        {
            return new Vector3Int(Mathf.RoundToInt(vector.x), Mathf.RoundToInt(vector.y), Mathf.RoundToInt(vector.z));
        }
    }

    [Serializable]
    public struct WorldGenParameters
    {
        public int roomCountMin;
        public int roomCountMax;
    }
}
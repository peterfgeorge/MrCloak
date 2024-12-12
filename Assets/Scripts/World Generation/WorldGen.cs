using System;
using System.Collections.Generic;
using System.Linq;
using Cysharp.Threading.Tasks;
using UnityEngine;
using UnityEngine.Experimental.Rendering;
using UnityEngine.Tilemaps;
using Random = UnityEngine.Random;

namespace DefaultNamespace.World_Generation
{
    public class WorldGen : MonoBehaviour, IExtendTransition
    {
        public int seed = 3;
        public WorldGenParameters parameters = new(){roomCountMin = 5, roomCountMax = 15};
        public Tilemap tilemap;
        public List<DungeonRoom> rooms = new();
        public float ppu = 96;
        private TileBase[] _tiles = Array.Empty<TileBase>();
        private TileBase[] _roomTiles = Array.Empty<TileBase>();

        public PlayerController player;
        [SerializeField] private SpriteRenderer fogOfWarSprite;
        [SerializeField] private Texture2D fogOfWarTexture;
        private bool _initialized;
        
        public UniTask OnInitialize()
        {
            _initialized = true;
            return Generate(seed, parameters);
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

            CreateFogOfWar();
        }

        private void CreateFogOfWar()
        {
            if(fogOfWarTexture != null)
                Destroy(fogOfWarTexture);
            tilemap.CompressBounds();
            var cellBounds = tilemap.cellBounds;
            fogOfWarTexture = new Texture2D(cellBounds.size.x, cellBounds.size.y, TextureFormat.R8, false)
                {
                    filterMode = FilterMode.Point
                };
            fogOfWarTexture.SetPixels32(Enumerable.Repeat(new Color32(0, 0, 0, 255), cellBounds.size.x * cellBounds.size.y).ToArray());
            fogOfWarTexture.Apply();

            var cellSize = tilemap.cellSize;
            var center = cellBounds.center;
            center.Scale(cellSize);
            var fogOfWarTransform = fogOfWarSprite.transform;
            fogOfWarTransform.position = center;
            fogOfWarTransform.localScale = new Vector3(cellBounds.size.x * cellSize.x, cellBounds.size.y * cellSize.y, 1);
            
            fogOfWarSprite.material.SetTexture("_Fog", fogOfWarTexture);
        }

        private void OnEnable()
        {
            if (_initialized) return;
            OnInitialize().Forget();
        }

        private void OnDisable()
        {
            if(fogOfWarTexture != null)
                Destroy(fogOfWarTexture);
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

        private void Update()
        {
            var texturePos= tilemap.WorldToCell(player.transform.position) - tilemap.cellBounds.min;
            Debug.Log(texturePos);
            fogOfWarTexture.SetPixel(texturePos.x, texturePos.y, Color.white);
            fogOfWarTexture.Apply();
        }
    }

    [Serializable]
    public struct WorldGenParameters
    {
        public int roomCountMin;
        public int roomCountMax;
    }
}
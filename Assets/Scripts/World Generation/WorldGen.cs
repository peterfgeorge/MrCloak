using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Cysharp.Threading.Tasks;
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
        public WorldGenParameters parameters = new(){roomCountMin = 5, roomCountMax = 15};
        public Tilemap tilemap;
        public List<DungeonRoom> rooms = new();
        public bool enableFogOfWar;
        public TileBase corridorBrush;
        public TileBase corridorPlaceholder;
        private TileBase[] _tiles = Array.Empty<TileBase>();
        private TileBase[] _roomTiles = Array.Empty<TileBase>();

        public PlayerController player;
        [SerializeField] private SpriteRenderer fogOfWarSprite;
        [SerializeField] private Texture2D fogOfWarTexture;
        private bool _initialized;
        private TileData _tileData;

        private List<(string, Vector3)> _debugText = new ();
        
        public UniTask OnInitialize()
        {
            _initialized = true;
            return Generate(seed, parameters);
        }

        public async UniTask Generate(int seed, WorldGenParameters parameters)
        {
            _debugText.Clear();
            tilemap.CompressBounds();
            Random.InitState(seed);
            var roomCount = Random.Range(parameters.roomCountMin, parameters.roomCountMax);
            
            for (var i = 0; i < roomCount; i++)
            {
                var room = rooms[Random.Range(0, rooms.Count)];
                SpawnRoom(room);
            }

            CreateFogOfWar();
            var cellBounds = tilemap.cellBounds;
            var cellBoundsPositions = cellBounds.allPositionsWithin.ToEnumerable().ToArray();
            Array.Resize(ref _tiles, cellBounds.size.x * cellBounds.size.y);
            var corridors = new List<IEnumerator<Vector3Int?>>();
            var placedCorridors = new List<Vector3Int>();
            
            for (var i = 0; i < tilemap.GetTilesBlockNonAlloc(tilemap.cellBounds, _tiles); i++)
            {
                if (_tiles[i] is not CorridorTile _) continue;
                var dir = Mathf.RoundToInt((tilemap.GetTransformMatrix(cellBoundsPositions[i]).rotation.eulerAngles.z / 90f) % 4);
                corridors.Add(WalkCorridors(cellBoundsPositions[i], dir).GetEnumerator());
            }

            var toBeRemoved = new List<int>();
            while (corridors.Count > 0)
            {
                toBeRemoved.Clear();
                for (var i = corridors.Count - 1; i >= 0; i--)
                {
                    if (!corridors[i].MoveNext())
                        toBeRemoved.Add(i);
                    else if(corridors[i].Current.HasValue)
                        placedCorridors.Add(corridors[i].Current.Value);
                }

                foreach (var index in toBeRemoved)
                {
                    corridors.RemoveAt(index);
                }
            }

            foreach (var placedCorridor in placedCorridors)
            {
                tilemap.SetTile(placedCorridor, corridorBrush);
            }
        }

        private IEnumerable<Vector3Int?> WalkCorridors(Vector3Int position, int dir, int corridorLength = 0)
        {
            var right = (dir + 1) % 4;
            var left = (dir + 3) % 4;
            if (corridorLength > 40)
            {
                _debugText.Add(($"broken too long! {corridorLength}", tilemap.CellToWorld(position)));
                foreach (var pos in CancelCorridor())
                {
                    yield return pos;
                }
                yield break;
            }
            
            tilemap.SetTile(position, corridorPlaceholder);
            
            if (tilemap.GetTile(position + DirectionToVector(right)) == corridorPlaceholder || 
                tilemap.GetTile(position + DirectionToVector(left)) == corridorPlaceholder ||
                tilemap.GetTile(position + DirectionToVector(dir)) == corridorPlaceholder)
            {
                _debugText.Add(($"success {corridorLength}", tilemap.CellToWorld(position)));
                for (int i = 0; i <= corridorLength; i++)
                {
                    yield return position - DirectionToVector(dir) * i;
                }
                yield break;
            }
            
            if (tilemap.GetTile(position + DirectionToVector(dir)) != null)
            {
                _debugText.Add(($"broken {corridorLength}", tilemap.CellToWorld(position)));
                foreach (var pos in CancelCorridor())
                {
                    yield return pos;
                }
                yield break;
            }
            
            //Move
            position += DirectionToVector(dir);
            
            //Paint more
            foreach (var corridorPos in WalkCorridors(position, dir, corridorLength + 1))
            {
                yield return corridorPos;
            }
            yield break;
            IEnumerable<Vector3Int?> CancelCorridor()
            {

                while (tilemap.GetTile(position + DirectionToVector(right)) != corridorPlaceholder &&
                    tilemap.GetTile(position + DirectionToVector(left)) != corridorPlaceholder &&
                    corridorLength >= 0)
                {
                    tilemap.SetTile(position, null);
                    position -= DirectionToVector(dir);
                    corridorLength--;
                    yield return null;
                }
                for (var i = 0; i <= corridorLength; i++)
                {
                    yield return position - DirectionToVector(dir) * i;
                }
            }
        }

        private void OnDrawGizmos()
        {
            Handles.BeginGUI();
            foreach (var pair in _debugText)
            {
                Handles.Label(pair.Item2, pair.Item1);
            }
            Handles.EndGUI();
        }

        private Vector3Int DirectionToVector(int direction)
        {
            return direction switch
            {
                0 => new Vector3Int(0, 1, 0),
                1 => new Vector3Int(-1, 0, 0),
                2 => new Vector3Int(0, -1, 0),
                3 => new Vector3Int(1, 0, 0),
                _ => new Vector3Int(0, 1, 0),
            };
        }

        private void CreateFogOfWar()
        {
            if (!enableFogOfWar) return;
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

        private static readonly Vector3Int One = new(1, 1);
        
        private void SpawnRoom(DungeonRoom room, int depth = 0)
        {
            if (depth > 20) return;
            room.tilemap.CompressBounds();
            var bounds = room.tilemap.cellBounds;
            bounds = new BoundsInt(bounds.position - One, bounds.size + One + One);
            var cellBounds = tilemap.cellBounds;
            
            if(bounds.size.y * bounds.size.x > _roomTiles.Length)
                Array.Resize(ref _roomTiles, bounds.size.y * bounds.size.x);
            
            room.tilemap.GetTilesBlockNonAlloc(bounds, _roomTiles);
            
            var matrices = bounds.allPositionsWithin.ToEnumerable().Select(pos => room.tilemap.GetTransformMatrix(pos)).ToArray();
            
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
            
            var positions = bounds.allPositionsWithin.ToEnumerable().ToArray();
            
            for (var i = 0; i < positions.Length; i++)
            {
                var pos = positions[i];
                tilemap.SetTransformMatrix(pos, matrices[i]);
            }
            
            tilemap.CompressBounds();
        }

        private Vector3Int ToInt(Vector3 vector)
        {
            return new Vector3Int(Mathf.RoundToInt(vector.x), Mathf.RoundToInt(vector.y), Mathf.RoundToInt(vector.z));
        }

        private void Update()
        {
            if (enableFogOfWar)
            {
                var texturePos = tilemap.WorldToCell(player.transform.position) - tilemap.cellBounds.min;
                fogOfWarTexture.SetPixel(texturePos.x, texturePos.y, Color.white);
                fogOfWarTexture.Apply();
            }
        }
    }

    [Serializable]
    public struct WorldGenParameters
    {
        public int roomCountMin;
        public int roomCountMax;
    }
}
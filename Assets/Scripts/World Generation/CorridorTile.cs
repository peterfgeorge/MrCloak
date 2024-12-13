using UnityEngine;
using UnityEngine.Tilemaps;

namespace World_Generation
{
    [CreateAssetMenu]
    public class CorridorTile : TileBase
    {
        public Sprite sprite;
        
        public override void GetTileData(Vector3Int position, ITilemap tilemap, ref TileData tileData)
        {
            tileData.sprite = sprite;
        }
    }
}
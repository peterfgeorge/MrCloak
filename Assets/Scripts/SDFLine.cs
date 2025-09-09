using UnityEngine;

namespace MrCloak
{
    [ExecuteAlways]
    [RequireComponent(typeof(MeshFilter), typeof(MeshRenderer))]
    public class SDFLine : MonoBehaviour
    {
        public Vector2 from;
        public float fromRadius;
        public Vector2 to = Vector2.one;
        public float toRadius = 4;
        private MeshFilter _meshFilter;
        private Mesh _mesh;
        private Vector3[] _vertices;
    
        private void Awake()
        {
            _meshFilter = GetComponent<MeshFilter>();
        }

        private void OnEnable()
        {
            _mesh = new Mesh();
            _vertices = new Vector3[4];
        
            var delta = to - from;
            var direction = delta.normalized;
            var directionPerpendicular = Vector2.Perpendicular(direction);
        
            _vertices[0] = from - direction * fromRadius + directionPerpendicular * fromRadius;
            _vertices[1] = from - direction * fromRadius - directionPerpendicular * fromRadius;
            _vertices[2] = to + direction * toRadius + directionPerpendicular * toRadius;
            _vertices[3] = to + direction * toRadius - directionPerpendicular * toRadius;
        
            _mesh.SetVertices(_vertices);
            _mesh.SetIndices(new []
            {
                0, 1, 2,
                1, 3, 2
            }, MeshTopology.Triangles, 0);
            _mesh.SetUVs(0, new []
            {
                new Vector2(-1, 0),
                new Vector2(0, -1),
                new Vector2(1, 2),
                new Vector2(2, 1),
            });
            // this is better but also worse in some aspects
            // var fromRadiusScaled = fromRadius * 1.415f;
            // var toRadiusScaled = toRadius * 1.415f;
            //
            // var fromOffset = direction * fromRadiusScaled;
            // var fromPerpendicularOffset = directionPerpendicular * fromRadiusScaled;
            //
            // var toOffset = direction * toRadiusScaled;
            // var toPerpendicularOffset = directionPerpendicular * toRadiusScaled;
            //
            // _vertices[0] = from + fromPerpendicularOffset;
            // _vertices[1] = from - fromOffset;
            // _vertices[2] = from - fromPerpendicularOffset;
            // _vertices[3] = from + fromOffset;
            //
            // _vertices[4] = to + toPerpendicularOffset;
            // _vertices[5] = to + toOffset;
            // _vertices[6] = to - toPerpendicularOffset;
            // _vertices[7] = to - toOffset;
            //
            // _mesh.SetVertices(_vertices);
            // _mesh.SetIndices(new []{
            //     2, 1, 0, 
            //     0, 3, 2, 
            //     4, 5, 6, 
            //     6, 7, 4,
            //     2, 3, 7,
            //     7, 3, 0,
            //     6, 2, 7,
            //     0, 4, 7
            // }, MeshTopology.Triangles, 0);
            //
            // var fromDst = 0.5f;
            // var toDst = 0.5f;
            //
            // _mesh.SetUVs(0, new []{
            //     new Vector2(-fromDst, fromDst),
            //     new Vector2(-fromDst, -fromDst),
            //     new Vector2(fromDst, -fromDst),
            //     new Vector2(fromDst, fromDst),
            //     
            //     new Vector2(1f - toDst, 1 + toDst),
            //     new Vector2(1 + toDst, 1 + toDst),
            //     new Vector2(1 + toDst, 1f - toDst),
            //     new Vector2(1 - toDst, 1 - toDst),
            // });
            // _mesh.SetUVs(1, new []
            // {
            //     new Vector2()
            // });
            _meshFilter.sharedMesh = _mesh;
        }

        private void OnDisable()
        {
            DestroyImmediate(_mesh);
        }
    }
}

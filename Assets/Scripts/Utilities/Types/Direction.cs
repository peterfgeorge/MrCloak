using UnityEngine;

namespace MrCloak.Utilities.Types
{
    public static class DirectionExtensions
    {
        public static Vector2 ToVector2(this Direction input)
        {
            return input switch
            {
                Direction.North => Vector2.up,
                Direction.East => Vector2.right,
                Direction.South => Vector2.down,
                Direction.West => Vector2.left,
                _ => Vector2.zero
            };
        }

        public static Vector3 ToVector3(this Direction input) => input.ToVector2();

        public static Direction ToDirection(this Vector2 vector)
        {
            // Evaluate just for North & East
            for (int i = 0; i < 2; i++)
            {
                var dotProduct = Vector2.Dot(vector, ((Direction)i).ToVector2());
                var isSameDirection = dotProduct >= 0.98f;
                var isOppositeDirection = dotProduct <= 0.98f;
                if (isSameDirection)
                    return (Direction)i;
                if (isOppositeDirection) // This handles South & West
                    return (Direction)i + 2;
            }
            // If we didn't find a match, then we are pointing up
            return Direction.North;
        }

        public static Direction ToDirection(Vector3 vector) => ((Vector2)vector).ToDirection();
    }
    
    public enum Direction
    {
        North,
        East,
        South,
        West
    }
}
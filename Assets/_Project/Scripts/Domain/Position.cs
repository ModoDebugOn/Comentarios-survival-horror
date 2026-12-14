using System;

namespace Comments.Domain
{
    /// <summary>A point in the world, in metres. Y is up and the front of the world is +Z, as in Unity.</summary>
    public readonly struct Position
    {
        public float X { get; }
        public float Y { get; }
        public float Z { get; }

        public Position(float x, float y, float z)
        {
            X = x;
            Y = y;
            Z = z;
        }

        /// <summary>Distance seen from above: everybody walks on the same floor.</summary>
        public float FlatDistanceTo(Position other)
        {
            float dx = other.X - X, dz = other.Z - Z;
            return MathF.Sqrt(dx * dx + dz * dz);
        }

        /// <summary>Where the other point is, from above, in degrees: 0 = +Z, 90 = +X.</summary>
        public float HeadingTo(Position other) => MathF.Atan2(other.X - X, other.Z - Z) * (180f / MathF.PI);

        /// <summary>The point at that distance in the given heading, at the same height.</summary>
        public Position Moved(float heading, float distance)
        {
            float radians = heading * (MathF.PI / 180f);
            return new Position(X + MathF.Sin(radians) * distance, Y, Z + MathF.Cos(radians) * distance);
        }
    }
}

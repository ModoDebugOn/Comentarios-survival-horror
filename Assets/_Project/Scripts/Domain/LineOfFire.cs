using System;

namespace Comments.Domain
{
    /// <summary>The straight line of the player's gun, seen from above.</summary>
    public static class LineOfFire
    {
        /// <summary>Whether the line crosses a body of that radius at that point, and how far along it.</summary>
        public static bool Crosses(Position origin, float heading, float range, Position body, float radius, out float along)
        {
            float radians = heading * (MathF.PI / 180f);
            float forwardX = MathF.Sin(radians), forwardZ = MathF.Cos(radians);
            float dx = body.X - origin.X, dz = body.Z - origin.Z;

            along = dx * forwardX + dz * forwardZ;
            float aside = MathF.Abs(dx * forwardZ - dz * forwardX);
            return along >= 0f && along <= range && aside <= radius;
        }
    }
}

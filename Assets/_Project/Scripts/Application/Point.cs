using Comments.Domain;

namespace Comments.Application
{
    /// <summary>A point as simple data: what crosses between the logic and Unity (no domain types).</summary>
    public readonly struct Point
    {
        public float X { get; }
        public float Y { get; }
        public float Z { get; }

        public Point(float x, float y, float z)
        {
            X = x;
            Y = y;
            Z = z;
        }
    }

    static class PointConversion
    {
        public static Position ToDomain(this Point p) => new Position(p.X, p.Y, p.Z);
        public static Point ToData(this Position p) => new Point(p.X, p.Y, p.Z);
    }
}

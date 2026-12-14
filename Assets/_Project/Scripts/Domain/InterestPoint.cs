namespace Comments.Domain
{
    /// <summary>An object the head may turn to.</summary>
    public sealed class InterestPoint
    {
        public int Id { get; }
        public Position Position { get; }

        /// <summary>How far it can be noticed.</summary>
        public float Radius { get; }

        /// <summary>When several are eligible, the highest wins.</summary>
        public int Priority { get; }

        public InterestPoint(int id, Position position, float radius, int priority)
        {
            Id = id;
            Position = position;
            Radius = radius;
            Priority = priority;
        }
    }
}

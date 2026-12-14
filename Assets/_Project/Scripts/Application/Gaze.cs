using System.Collections.Generic;

namespace Comments.Application
{
    /// <summary>One object of interest, as simple data.</summary>
    public readonly struct PointData
    {
        public int Id { get; }
        public Point Position { get; }
        public float Radius { get; }
        public int Priority { get; }

        public PointData(int id, Point position, float radius, int priority)
        {
            Id = id;
            Position = position;
            Radius = radius;
            Priority = priority;
        }
    }

    public sealed class GazeInput
    {
        public Point Head;
        public float Facing;
        public bool TurnOn = true;
        public float AttentionAngle = 110f;
        public float NeckLimit = 70f;
        public float TurnSpeed = 180f;
        public IReadOnlyList<PointData> Points;
    }

    public readonly struct GazeState
    {
        public float HeadAngle { get; }
        public bool HasTarget { get; }
        public PointData Target { get; }
        public bool TurnOn { get; }
        public float AttentionAngle { get; }
        public float NeckLimit { get; }
        public IReadOnlyList<PointData> Points { get; }

        public GazeState(float headAngle, bool hasTarget, PointData target, bool turnOn,
                         float attentionAngle, float neckLimit, IReadOnlyList<PointData> points)
        {
            HeadAngle = headAngle;
            HasTarget = hasTarget;
            Target = target;
            TurnOn = turnOn;
            AttentionAngle = attentionAngle;
            NeckLimit = neckLimit;
            Points = points;
        }
    }

    public interface IGazeOutput
    {
        /// <summary>The head has a new target, or has lost it.</summary>
        void OnTargetChanged(GazeState state);

        void OnUpdate(GazeState state);
    }
}

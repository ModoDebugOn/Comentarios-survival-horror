using System;

namespace Comments.Domain
{
    /// <summary>What an enemy's eyes get from somebody. The reason matters: it is what the debug layer draws.</summary>
    public enum Sight
    {
        OutsideCone,
        Blocked,
        Seen,
    }

    /// <summary>The vision rule: first the cone (range and angle), then the walls.</summary>
    public sealed class Vision
    {
        public float Range { get; }

        /// <summary>Half the opening of the cone, in degrees.</summary>
        public float HalfAngle { get; }

        public Vision(float range, float halfAngle)
        {
            if (range < 0f) throw new ArgumentOutOfRangeException(nameof(range));
            if (halfAngle < 0f || halfAngle > 180f) throw new ArgumentOutOfRangeException(nameof(halfAngle));
            Range = range;
            HalfAngle = halfAngle;
        }

        public bool InCone(Position eyes, float facing, Position target)
        {
            float distance = eyes.FlatDistanceTo(target);
            if (distance > Range) return false;
            // Right on top there is no direction to measure: it counts as inside.
            return distance <= 0f || MathF.Abs(Angles.Delta(facing, eyes.HeadingTo(target))) <= HalfAngle;
        }

        /// <param name="hasLineOfSight">Whether no wall is in between: the caller asks the world.</param>
        public Sight Evaluate(Position eyes, float facing, Position target, bool hasLineOfSight)
        {
            if (!InCone(eyes, facing, target)) return Sight.OutsideCone;
            return hasLineOfSight ? Sight.Seen : Sight.Blocked;
        }
    }
}

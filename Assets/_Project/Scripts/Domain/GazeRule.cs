using System;
using System.Collections.Generic;

namespace Comments.Domain
{
    /// <summary>
    /// Where the head looks: among the points within their radius and inside the attention angle,
    /// the one with most priority, and on a tie the nearest. Our own rule: we do not know how any game does it.
    /// </summary>
    public static class GazeRule
    {
        public static bool IsEligible(Position head, float facing, float attentionAngle, InterestPoint point) =>
            head.FlatDistanceTo(point.Position) <= point.Radius
            && MathF.Abs(Angles.Delta(facing, head.HeadingTo(point.Position))) <= attentionAngle;

        /// <summary>The chosen point, or null.</summary>
        public static InterestPoint Choose(Position head, float facing, float attentionAngle, IEnumerable<InterestPoint> points)
        {
            InterestPoint best = null;
            float bestDistance = float.MaxValue;
            foreach (InterestPoint point in points)
            {
                if (!IsEligible(head, facing, attentionAngle, point)) continue;

                float distance = head.FlatDistanceTo(point.Position);
                if (best == null || point.Priority > best.Priority
                    || (point.Priority == best.Priority && distance < bestDistance))
                {
                    best = point;
                    bestDistance = distance;
                }
            }
            return best;
        }
    }
}

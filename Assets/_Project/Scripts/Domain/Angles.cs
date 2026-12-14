using System;

namespace Comments.Domain
{
    /// <summary>Small helpers for angles in degrees.</summary>
    public static class Angles
    {
        /// <summary>The short turn from one angle to the other, between -180 and 180. Positive = right.</summary>
        public static float Delta(float from, float to)
        {
            float delta = (to - from) % 360f;
            if (delta > 180f) delta -= 360f;
            if (delta <= -180f) delta += 360f;
            return delta;
        }

        /// <summary>Moves a value towards a target by at most maxStep (never past it).</summary>
        public static float MoveTowards(float current, float target, float maxStep)
        {
            float delta = target - current;
            if (MathF.Abs(delta) <= maxStep) return target;
            return current + MathF.Sign(delta) * maxStep;
        }
    }
}

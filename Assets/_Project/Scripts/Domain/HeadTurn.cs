using System;

namespace Comments.Domain
{
    /// <summary>
    /// The head's turn relative to the body (0 = ahead, positive = right). It moves smoothly and
    /// never further than the neck lets it.
    /// </summary>
    public sealed class HeadTurn
    {
        public float Angle { get; private set; }

        public void Step(float wanted, float neckLimit, float speed, float seconds)
        {
            if (seconds <= 0f) return;
            float target = Math.Clamp(wanted, -neckLimit, neckLimit);
            Angle = Angles.MoveTowards(Angle, target, speed * seconds);
        }

        public void Reset() => Angle = 0f;
    }
}

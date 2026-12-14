using UnityEngine;

namespace Comments.Infrastructure
{
    /// <summary>Something that plays the demo instead of the keyboard and the mouse (a scripted recording).</summary>
    public interface IInputOverride
    {
        /// <summary>While true the real devices are ignored.</summary>
        bool Active { get; }
        Vector2 Move { get; }
        bool AimHeld { get; }
        /// <summary>The point on the scene he is aiming at.</summary>
        Vector3 AimAt { get; }
        /// <summary>True once per press of "Fire", "Order" or "Hide".</summary>
        bool Pressed(string button);
    }

    public static class DemoInput
    {
        public static IInputOverride Override;

        public static IInputOverride Scripted => Override != null && Override.Active ? Override : null;
    }
}

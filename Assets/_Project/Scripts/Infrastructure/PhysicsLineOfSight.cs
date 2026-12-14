using Comments.Application;
using UnityEngine;

namespace Comments.Infrastructure
{
    /// <summary>
    /// Answers whether there is a wall in between, at eye height. The characters are on the
    /// Ignore Raycast layer, so only the scenery blocks.
    /// </summary>
    public sealed class PhysicsLineOfSight : ILineOfSight
    {
        public const float EyeHeight = 1.2f;

        public bool HasLineOfSight(Point from, Point to) =>
            !Physics.Linecast(new Vector3(from.X, from.Y + EyeHeight, from.Z),
                              new Vector3(to.X, to.Y + EyeHeight, to.Z),
                              Physics.DefaultRaycastLayers, QueryTriggerInteraction.Ignore);
    }
}

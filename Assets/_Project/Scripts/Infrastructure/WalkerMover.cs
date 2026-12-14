using UnityEngine;
using UnityEngine.AI;

namespace Comments.Infrastructure
{
    /// <summary>Walks a character to where the logic says, going round the furniture.</summary>
    [RequireComponent(typeof(CharacterController))]
    public sealed class WalkerMover : MonoBehaviour
    {
        public float Speed = 2f;
        public float TurnSpeed = 270f;

        const float Close = 0.15f;
        CharacterController body;
        NavMeshPath path;

        CharacterController Body => body != null ? body : body = GetComponent<CharacterController>();

        /// <summary>Off while carried or hidden: it must not push or be pushed.</summary>
        public bool Solid
        {
            set => Body.enabled = value;
        }

        /// <returns>Whether it is walking.</returns>
        public bool WalkTo(Vector3 destination, float seconds)
        {
            Vector3 left = destination - transform.position;
            left.y = 0f;
            if (left.magnitude <= Close || !Body.enabled) return false;

            Vector3 way = NextCorner(destination) - transform.position;
            way.y = 0f;
            if (way.sqrMagnitude < 0.0001f) return false;

            Vector3 direction = way.normalized;
            Body.Move(direction * Mathf.Min(Speed * seconds, way.magnitude));
            Vector3 p = transform.position;
            transform.position = new Vector3(p.x, 0f, p.z);
            transform.rotation = Quaternion.RotateTowards(transform.rotation,
                Quaternion.LookRotation(direction), TurnSpeed * seconds);
            return true;
        }

        /// <summary>The next turn of the path; the destination itself if there is no path.</summary>
        Vector3 NextCorner(Vector3 destination)
        {
            if (path == null) path = new NavMeshPath();
            if (!NavMesh.SamplePosition(transform.position, out NavMeshHit from, 1.5f, NavMesh.AllAreas)
                || !NavMesh.SamplePosition(destination, out NavMeshHit to, 1.5f, NavMesh.AllAreas)
                || !NavMesh.CalculatePath(from.position, to.position, NavMesh.AllAreas, path))
                return destination;

            Vector3[] corners = path.corners;
            for (int i = 1; i < corners.Length; i++)
            {
                Vector3 step = corners[i] - transform.position;
                step.y = 0f;
                if (step.magnitude > Close) return corners[i];
            }
            return destination;
        }

        public void Teleport(Vector3 position, float yaw)
        {
            bool wasEnabled = Body.enabled;
            Body.enabled = false;
            transform.SetPositionAndRotation(position, Quaternion.Euler(0f, yaw, 0f));
            Body.enabled = wasEnabled;
        }
    }
}

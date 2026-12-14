using UnityEngine;

namespace Comments.Infrastructure
{
    /// <summary>
    /// Third person over the right shoulder, closer while aiming, and a high view of the whole room
    /// to explain who sees whom. Walls and furniture push it forwards so they never hide the escort.
    /// </summary>
    public sealed class FollowCamera : MonoBehaviour
    {
        public Transform Target;
        public Vector2 RoomSize = new Vector2(22f, 22f);

        [Header("Third person")]
        public float Height = 2.1f;
        public float Distance = 5.6f;
        public float Shoulder = 1.2f;
        public float AimDistance = 3f;
        public float AimShoulder = 1.4f;
        public float Sensitivity = 0.12f;
        public float MinPitch = -5f, MaxPitch = 50f;

        public float Yaw { get; private set; }
        public float Pitch { get; private set; } = 22f;
        public bool Overhead { get; private set; }

        /// <summary>From ahead, looking back: the view where the face is seen.</summary>
        public bool Front { get; private set; }

        public void ToggleFront() => Front = !Front;

        Camera view;
        bool aiming;
        float blend;

        public void Look(Vector2 delta)
        {
            if (Overhead) return;
            Yaw += delta.x * Sensitivity;
            Pitch = Mathf.Clamp(Pitch - delta.y * Sensitivity, MinPitch, MaxPitch);
        }

        public void SetAiming(bool value) => aiming = value;

        /// <summary>Up to the high view or back. The high view always has the door at the top.</summary>
        public void ToggleOverhead()
        {
            Overhead = !Overhead;
            if (Overhead) Yaw = 0f;
        }

        public void Snap()
        {
            Yaw = 0f;
            Pitch = 22f;
            blend = 0f;
            Place(1f);
        }

        void Start() => Snap();

        void LateUpdate() => Place(1f - Mathf.Exp(-12f * Time.deltaTime));

        void Place(float follow)
        {
            if (Target == null) return;
            if (view == null) view = GetComponent<Camera>();

            if (Overhead)
            {
                // High enough to fit the whole room, also in a tall 9:16 frame.
                float aspect = view != null ? view.aspect : 16f / 9f;
                float tan = Mathf.Tan(25f * Mathf.Deg2Rad) * 2f;
                float up = Mathf.Max((RoomSize.y + 4f) / tan, (RoomSize.x + 2f) / (tan * aspect));
                var rotation = Quaternion.Euler(80f, 0f, 0f);
                var centre = new Vector3(0f, 0f, RoomSize.y / 2f);
                transform.position = Vector3.Lerp(transform.position, centre - rotation * Vector3.forward * up, follow * 0.6f);
                transform.rotation = Quaternion.Slerp(transform.rotation, rotation, follow * 0.6f);
                return;
            }

            if (Front)
            {
                var heading = Quaternion.Euler(0f, Yaw, 0f);
                Vector3 face = Target.position + Vector3.up * 1.4f;
                Vector3 from = Push(face, face + heading * new Vector3(1.1f, 0.5f, 3.2f));
                transform.position = follow >= 1f ? from : Vector3.Lerp(transform.position, from, Mathf.Max(follow, 0.5f));
                transform.rotation = Quaternion.LookRotation(face - transform.position);
                return;
            }

            blend = Mathf.Lerp(blend, aiming ? 1f : 0f, follow);
            float distance = Mathf.Lerp(Distance, AimDistance, blend);
            float shoulder = Mathf.Lerp(Shoulder, AimShoulder, blend);

            var look = Quaternion.Euler(Pitch, Yaw, 0f);
            Vector3 pivot = Target.position + Vector3.up * Height;
            Vector3 wanted = pivot + look * new Vector3(shoulder, 0f, -distance);
            wanted = Push(pivot, wanted);

            transform.position = follow >= 1f ? wanted : Vector3.Lerp(transform.position, wanted, Mathf.Max(follow, 0.5f));
            transform.rotation = look;
        }

        /// <summary>The characters are on Ignore Raycast, so only the scenery pushes the camera.</summary>
        static Vector3 Push(Vector3 pivot, Vector3 wanted)
        {
            Vector3 way = wanted - pivot;
            return Physics.SphereCast(pivot, 0.25f, way.normalized, out RaycastHit hit, way.magnitude,
                Physics.DefaultRaycastLayers, QueryTriggerInteraction.Ignore)
                ? pivot + way.normalized * hit.distance
                : wanted;
        }
    }
}

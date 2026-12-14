using UnityEngine;

namespace Comments.Presentation
{
    /// <summary>How she looks: standing, ducking, over a shoulder or inside the chest.</summary>
    public sealed class CompanionView : MonoBehaviour
    {
        /// <summary>The visible model, child of the character: the root stays on the floor.</summary>
        public Transform Body;

        /// <summary>The lid of the chest she hides in.</summary>
        public Transform Lid;

        public float Smoothing = 10f;

        bool crouched, carried, hidden;

        public void Show(bool isCrouched, bool isCarried, bool isHidden)
        {
            crouched = isCrouched;
            carried = isCarried;
            if (hidden != isHidden)
                foreach (Renderer r in Body.GetComponentsInChildren<Renderer>()) r.enabled = !isHidden;
            hidden = isHidden;
        }

        void Update()
        {
            float blend = 1f - Mathf.Exp(-Smoothing * Time.deltaTime);

            // Carried: lying across, above the carrier. The model's centre is 1 m over Body.
            Vector3 position = carried ? new Vector3(1f, 2.3f, 0f) : Vector3.zero;
            Quaternion rotation = carried ? Quaternion.Euler(0f, 0f, 90f) : Quaternion.identity;
            var scale = new Vector3(1f, crouched ? 0.6f : 1f, 1f);
            if (carried) position.y += Mathf.Sin(Time.time * 9f) * 0.06f;

            Body.localPosition = Vector3.Lerp(Body.localPosition, position, blend);
            Body.localRotation = Quaternion.Slerp(Body.localRotation, rotation, blend);
            Body.localScale = Vector3.Lerp(Body.localScale, scale, blend);

            // The lid drops shut once she is in.
            if (Lid != null)
                Lid.localRotation = Quaternion.Slerp(Lid.localRotation, Quaternion.Euler(hidden ? 0f : -70f, 0f, 0f), blend);
        }
    }
}

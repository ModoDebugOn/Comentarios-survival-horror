using UnityEngine;

namespace Comments.Presentation
{
    /// <summary>Turns the head to the side. Only around Y: the capsule is round, so no seam shows.</summary>
    public sealed class HeadView : MonoBehaviour
    {
        public Transform Head;

        public void Show(float angle) => Head.localRotation = Quaternion.Euler(0f, angle, 0f);
    }
}

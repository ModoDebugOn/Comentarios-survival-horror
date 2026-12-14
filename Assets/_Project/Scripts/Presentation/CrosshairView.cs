using UnityEngine;

namespace Comments.Presentation
{
    /// <summary>The cross in the middle of the screen while aiming in third person.</summary>
    public sealed class CrosshairView : MonoBehaviour
    {
        public GameObject Cross;

        public void SetShown(bool shown) => Cross.SetActive(shown);
    }
}

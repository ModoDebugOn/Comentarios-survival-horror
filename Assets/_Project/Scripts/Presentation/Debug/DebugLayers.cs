using UnityEngine;

namespace Comments.Presentation
{
    /// <summary>Which of the four debug layers are on. All start off.</summary>
    public sealed class DebugLayers : MonoBehaviour
    {
        public const int Count = 4;
        readonly bool[] on = new bool[Count];

        public bool IsOn(int layer) => on[layer];

        public void Toggle(int layer) => on[layer] = !on[layer];

        /// <summary>All on; if they all are already, all off.</summary>
        public void ToggleAll()
        {
            bool all = true;
            foreach (bool layer in on) all &= layer;
            for (int i = 0; i < Count; i++) on[i] = !all;
        }
    }
}

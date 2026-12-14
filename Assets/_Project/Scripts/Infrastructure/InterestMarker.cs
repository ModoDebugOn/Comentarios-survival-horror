using Comments.Presentation;
using UnityEngine;

namespace Comments.Infrastructure
{
    /// <summary>Marks an object the head may turn to. The marker's position is what it looks at.</summary>
    public sealed class InterestMarker : MonoBehaviour
    {
        public float Radius = 4f;
        public int Priority;

        /// <summary>Only for objects that can be examined up close.</summary>
        public NoteView Note;
        public NoteContent Content;
    }
}

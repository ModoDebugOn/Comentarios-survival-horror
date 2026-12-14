using UnityEngine;

namespace Comments.Infrastructure
{
    /// <summary>What a sheet says: a viewer's comment, copied as written, and who wrote it.</summary>
    [CreateAssetMenu(menuName = "Comments/Note", fileName = "Note")]
    public sealed class NoteContent : ScriptableObject
    {
        [TextArea(4, 10)] public string Text;
        public string Signature;
    }
}

using UnityEngine;

namespace Comments.Presentation
{
    /// <summary>Fade to black when they take her away. No text: the only words on screen are the notes.</summary>
    [RequireComponent(typeof(CanvasGroup))]
    public sealed class EndScreenView : MonoBehaviour
    {
        public float FadeSeconds = 1.2f;

        CanvasGroup group;
        bool shown;

        CanvasGroup Group => group != null ? group : group = GetComponent<CanvasGroup>();

        public void SetShown(bool value)
        {
            shown = value;
            if (!value) Group.alpha = 0f;
        }

        void Update()
        {
            if (shown) Group.alpha = Mathf.MoveTowards(Group.alpha, 1f, Time.deltaTime / FadeSeconds);
        }
    }
}

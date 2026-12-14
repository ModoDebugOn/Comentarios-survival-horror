using UnityEngine;

namespace Comments.Presentation
{
    /// <summary>A lurching walk, and the reel of a shot enemy.</summary>
    public sealed class EnemyView : MonoBehaviour
    {
        public Transform Body;

        bool stunned;
        Vector3 last;
        float step;

        public void Show(bool isStunned) => stunned = isStunned;

        void Start() => last = transform.position;

        void Update()
        {
            step += Vector3.Distance(transform.position, last) * 4f;
            last = transform.position;

            float roll = Mathf.Sin(step) * 6f;
            Quaternion rotation = stunned
                ? Quaternion.Euler(-28f, 0f, Mathf.Sin(Time.time * 12f) * 5f)
                : Quaternion.Euler(4f, 0f, roll);
            Body.localRotation = Quaternion.Slerp(Body.localRotation, rotation, 1f - Mathf.Exp(-10f * Time.deltaTime));
        }
    }
}

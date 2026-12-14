using UnityEngine;

namespace Comments.Presentation
{
    /// <summary>The pistol, only in hand while aiming, with its flash and the trace of the shot.</summary>
    public sealed class GunView : MonoBehaviour
    {
        public GameObject Gun;
        public Transform Muzzle;
        public LineRenderer Trace;
        public Light Flash;
        public float FlashSeconds = 0.08f;

        float left;

        public void SetDrawn(bool drawn) => Gun.SetActive(drawn);

        public void Fire(Vector3 end)
        {
            Trace.SetPosition(0, Muzzle.position);
            Trace.SetPosition(1, end);
            Trace.enabled = true;
            Flash.enabled = true;
            left = FlashSeconds;
        }

        void Update()
        {
            if (left <= 0f) return;
            left -= Time.deltaTime;
            if (left > 0f) return;
            Trace.enabled = false;
            Flash.enabled = false;
        }
    }
}

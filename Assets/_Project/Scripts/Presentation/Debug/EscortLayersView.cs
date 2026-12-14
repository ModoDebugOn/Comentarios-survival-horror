using System.Collections.Generic;
using UnityEngine;

namespace Comments.Presentation
{
    /// <summary>What an enemy's eyes are doing with her, as the debug layers need it.</summary>
    public enum SightMark
    {
        Nothing,
        Detected,
        Ignored,
        Blocked,
        Stunned,
    }

    /// <summary>1 vision cones, 2 vision rays, 3 her place behind him, 4 the "ignored" mark.</summary>
    public sealed class EscortLayersView : MonoBehaviour
    {
        public DebugLayers Layers;
        public Material Material;
        public Transform Companion;
        public List<Transform> Enemies = new List<Transform>();

        const float Floor = 0.04f, Eyes = 1.2f;
        static readonly Color Calm = new Color(1f, 0.85f, 0.25f, 0.22f);
        static readonly Color Alert = new Color(1f, 0.15f, 0.1f, 0.38f);
        static readonly Color Dazed = new Color(0.6f, 0.6f, 0.65f, 0.15f);
        static readonly Color Red = new Color(1f, 0.15f, 0.1f, 1f);
        static readonly Color Grey = new Color(0.75f, 0.78f, 0.82f, 0.95f);
        static readonly Color Faint = new Color(0.75f, 0.78f, 0.82f, 0.4f);
        static readonly Color Green = new Color(0.25f, 1f, 0.55f, 1f);
        static readonly Color Cyan = new Color(0.35f, 0.9f, 1f, 1f);

        readonly List<DebugFan> cones = new List<DebugFan>();
        readonly List<LineRenderer> rays = new List<LineRenderer>();
        LineRenderer ring, leash, eye, pupil, slash;
        SightMark[] marks;
        float range, halfAngle;
        Vector3 followPoint;
        bool following, ignored;

        void Awake()
        {
            marks = new SightMark[Enemies.Count];
            for (int i = 0; i < Enemies.Count; i++)
            {
                cones.Add(new DebugFan(transform, Material));
                rays.Add(DebugDraw.Line(transform, Material, 0.09f));
            }
            ring = DebugDraw.Line(transform, Material, 0.08f);
            leash = DebugDraw.Line(transform, Material, 0.05f);
            eye = DebugDraw.Line(transform, Material, 0.07f);
            pupil = DebugDraw.Line(transform, Material, 0.12f);
            slash = DebugDraw.Line(transform, Material, 0.1f);
        }

        public void SetVision(float visionRange, float visionHalfAngle)
        {
            range = visionRange;
            halfAngle = visionHalfAngle;
        }

        public void SetEnemy(int index, SightMark mark) => marks[index] = mark;

        public void SetCompanion(Vector3 place, bool isFollowing, bool isIgnored)
        {
            followPoint = place;
            following = isFollowing;
            ignored = isIgnored;
        }

        void LateUpdate()
        {
            for (int i = 0; i < Enemies.Count; i++)
            {
                Transform enemy = Enemies[i];
                if (Layers.IsOn(0))
                {
                    Color colour = marks[i] == SightMark.Detected ? Alert : marks[i] == SightMark.Stunned ? Dazed : Calm;
                    cones[i].Show(colour, new Vector3(enemy.position.x, Floor, enemy.position.z),
                        enemy.eulerAngles.y, halfAngle, range, Eyes);
                }
                else cones[i].Hide();
                Ray(i, enemy);
            }

            if (Layers.IsOn(2) && following)
            {
                var place = new Vector3(followPoint.x, Floor + 0.02f, followPoint.z);
                DebugDraw.Ring(ring, Green, place, 0.45f);
                DebugDraw.Show(leash, Green, new Vector3(Companion.position.x, Floor + 0.02f, Companion.position.z), place);
            }
            else ring.enabled = leash.enabled = false;

            CrossedEye(Layers.IsOn(3) && ignored);
        }

        void Ray(int i, Transform enemy)
        {
            SightMark mark = marks[i];
            if (!Layers.IsOn(1) || mark == SightMark.Nothing || mark == SightMark.Stunned)
            {
                rays[i].enabled = false;
                return;
            }
            Vector3 from = enemy.position + Vector3.up * Eyes;
            Vector3 to = Companion.position + Vector3.up * Eyes;
            // Blocked, the ray dies where the wall is.
            if (mark == SightMark.Blocked && Physics.Linecast(from, to, out RaycastHit hit,
                    Physics.DefaultRaycastLayers, QueryTriggerInteraction.Ignore))
                to = hit.point;
            Color colour = mark == SightMark.Detected ? Red : mark == SightMark.Ignored ? Grey : Faint;
            DebugDraw.Show(rays[i], colour, from, to);
        }

        /// <summary>A crossed-out eye over her head, always facing the camera. No words.</summary>
        void CrossedEye(bool shown)
        {
            Camera view = Camera.main;
            if (!shown || view == null)
            {
                eye.enabled = pupil.enabled = slash.enabled = false;
                return;
            }
            Vector3 centre = Companion.position + Vector3.up * 2.75f;
            Vector3 right = view.transform.right, up = view.transform.up;

            var outline = new Vector3[33];
            for (int i = 0; i < outline.Length; i++)
            {
                float a = i / 32f * Mathf.PI * 2f;
                float y = Mathf.Sin(a);
                outline[i] = centre + right * (Mathf.Cos(a) * 0.5f) + up * (Mathf.Sign(y) * Mathf.Pow(Mathf.Abs(y), 1.4f) * 0.27f);
            }
            DebugDraw.Show(eye, Cyan, outline);
            DebugDraw.Show(pupil, Cyan, centre - right * 0.07f, centre + right * 0.07f);
            DebugDraw.Show(slash, Red, centre - right * 0.45f - up * 0.35f, centre + right * 0.45f + up * 0.35f);
        }
    }
}

using System.Collections.Generic;
using UnityEngine;

namespace Comments.Presentation
{
    /// <summary>One object of interest, as the debug layers need it.</summary>
    public struct GazeMark
    {
        public Vector3 Position;
        public float Radius;
        public int Priority;
        public bool Chosen;
    }

    /// <summary>1 radius of each object, 2 the head's angles, 3 the look, 4 priorities.</summary>
    public sealed class GazeLayersView : MonoBehaviour
    {
        public DebugLayers Layers;
        public Material Material;
        public Transform Player;

        const float Floor = 0.04f, HeadHeight = 1.6f;
        static readonly Color Idle = new Color(0.35f, 0.75f, 1f, 0.45f);
        static readonly Color Inside = new Color(0.35f, 0.9f, 1f, 1f);
        static readonly Color Won = new Color(1f, 0.8f, 0.2f, 1f);
        static readonly Color Neck = new Color(1f, 0.8f, 0.2f, 0.3f);
        static readonly Color Notice = new Color(0.35f, 0.75f, 1f, 0.12f);

        readonly List<LineRenderer> rings = new List<LineRenderer>();
        readonly List<LineRenderer[]> pips = new List<LineRenderer[]>();
        DebugFan neck, notice;
        LineRenderer look;
        IReadOnlyList<GazeMark> marks = new GazeMark[0];
        float neckLimit, attention;

        void Awake()
        {
            notice = new DebugFan(transform, Material);
            neck = new DebugFan(transform, Material);
            look = DebugDraw.Line(transform, Material, 0.05f);
        }

        public void Show(IReadOnlyList<GazeMark> points, float neckDegrees, float attentionDegrees)
        {
            marks = points;
            neckLimit = neckDegrees;
            attention = attentionDegrees;
            while (rings.Count < points.Count)
            {
                rings.Add(DebugDraw.Line(transform, Material, 0.06f));
                pips.Add(new[]
                {
                    DebugDraw.Line(transform, Material, 0.14f),
                    DebugDraw.Line(transform, Material, 0.14f),
                    DebugDraw.Line(transform, Material, 0.14f),
                });
            }
        }

        void LateUpdate()
        {
            Camera view = Camera.main;
            Vector3 feet = new Vector3(Player.position.x, Floor, Player.position.z);

            for (int i = 0; i < marks.Count; i++)
            {
                GazeMark mark = marks[i];
                var centre = new Vector3(mark.Position.x, Floor + 0.01f * i, mark.Position.z);
                bool inside = Vector3.Distance(new Vector3(feet.x, 0f, feet.z), new Vector3(centre.x, 0f, centre.z)) <= mark.Radius;
                Color colour = mark.Chosen ? Won : inside ? Inside : Idle;

                if (Layers.IsOn(0)) DebugDraw.Ring(rings[i], colour, centre, mark.Radius);
                else rings[i].enabled = false;

                // One, two or three dots over the object.
                for (int p = 0; p < 3; p++)
                {
                    if (!Layers.IsOn(3) || p > mark.Priority || view == null)
                    {
                        pips[i][p].enabled = false;
                        continue;
                    }
                    Vector3 dot = mark.Position + Vector3.up * 0.6f
                                  + view.transform.right * ((p - mark.Priority * 0.5f) * 0.22f);
                    float size = mark.Chosen ? 0.11f : 0.085f;
                    DebugDraw.Show(pips[i][p], mark.Chosen ? Won : Inside,
                        dot - view.transform.right * size * 0.5f, dot + view.transform.right * size * 0.5f);
                    pips[i][p].widthMultiplier = size * 2f;
                }
            }

            if (Layers.IsOn(1))
            {
                float facing = Player.eulerAngles.y;
                notice.Show(Notice, feet, facing, attention, 3.2f);
                neck.Show(Neck, feet + Vector3.up * 0.01f, facing, neckLimit, 2.2f);
            }
            else
            {
                notice.Hide();
                neck.Hide();
            }

            look.enabled = false;
            if (!Layers.IsOn(2)) return;
            foreach (GazeMark mark in marks)
                if (mark.Chosen)
                    DebugDraw.Show(look, Won, Player.position + Vector3.up * HeadHeight, mark.Position);
        }
    }
}

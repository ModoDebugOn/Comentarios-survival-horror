using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

namespace Comments.Presentation
{
    /// <summary>Lines, rings and flat fans that show in the Game view, built when the scene runs.</summary>
    static class DebugDraw
    {
        public static LineRenderer Line(Transform parent, Material material, float width)
        {
            var line = new GameObject("Line").AddComponent<LineRenderer>();
            line.transform.SetParent(parent, false);
            line.sharedMaterial = material;
            line.widthMultiplier = width;
            line.shadowCastingMode = ShadowCastingMode.Off;
            line.receiveShadows = false;
            line.positionCount = 0;
            line.enabled = false;
            return line;
        }

        public static void Show(LineRenderer line, Color colour, params Vector3[] points)
        {
            line.enabled = true;
            line.startColor = line.endColor = colour;
            line.positionCount = points.Length;
            line.SetPositions(points);
        }

        public static void Ring(LineRenderer line, Color colour, Vector3 centre, float radius)
        {
            var points = new Vector3[49];
            for (int i = 0; i < points.Length; i++)
            {
                float a = i / 48f * Mathf.PI * 2f;
                points[i] = centre + new Vector3(Mathf.Sin(a), 0f, Mathf.Cos(a)) * radius;
            }
            Show(line, colour, points);
        }
    }

    /// <summary>A filled fan on the floor with its outline: a vision cone or an angle.</summary>
    sealed class DebugFan
    {
        const int Steps = 40;
        readonly Mesh mesh = new Mesh();
        readonly GameObject filled;
        readonly LineRenderer outline;
        readonly List<Vector3> vertices = new List<Vector3>();
        readonly List<Color> colours = new List<Color>();

        public DebugFan(Transform parent, Material material)
        {
            filled = new GameObject("Fan", typeof(MeshFilter), typeof(MeshRenderer));
            filled.transform.SetParent(parent, false);
            filled.GetComponent<MeshFilter>().sharedMesh = mesh;
            var renderer = filled.GetComponent<MeshRenderer>();
            renderer.sharedMaterial = material;
            renderer.shadowCastingMode = ShadowCastingMode.Off;
            outline = DebugDraw.Line(parent, material, 0.05f);
            Hide();
        }

        public void Hide()
        {
            filled.SetActive(false);
            outline.enabled = false;
        }

        /// <param name="blockHeight">Height at which walls cut the fan; 0 = nothing cuts it.</param>
        public void Show(Color colour, Vector3 centre, float facing, float halfAngle, float radius, float blockHeight = 0f)
        {
            vertices.Clear();
            colours.Clear();
            vertices.Add(centre);
            for (int i = 0; i <= Steps; i++)
            {
                float angle = facing - halfAngle + halfAngle * 2f * i / Steps;
                Vector3 way = Quaternion.Euler(0f, angle, 0f) * Vector3.forward;
                float reach = radius;
                if (blockHeight > 0f && Physics.Raycast(new Vector3(centre.x, blockHeight, centre.z), way, out RaycastHit hit,
                        radius, Physics.DefaultRaycastLayers, QueryTriggerInteraction.Ignore))
                    reach = hit.distance;
                vertices.Add(centre + way * reach);
            }

            var triangles = new int[Steps * 3];
            for (int i = 0; i < Steps; i++)
            {
                triangles[i * 3] = 0;
                triangles[i * 3 + 1] = i + 1;
                triangles[i * 3 + 2] = i + 2;
            }
            for (int i = 0; i < vertices.Count; i++) colours.Add(colour);

            mesh.Clear();
            mesh.SetVertices(vertices);
            mesh.SetColors(colours);
            mesh.triangles = triangles;
            mesh.RecalculateBounds();
            filled.SetActive(true);

            var edge = new List<Vector3>(vertices) { centre };
            DebugDraw.Show(outline, new Color(colour.r, colour.g, colour.b, 0.9f), edge.ToArray());
        }
    }
}

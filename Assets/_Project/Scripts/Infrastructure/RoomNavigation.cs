using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;

namespace Comments.Infrastructure
{
    /// <summary>
    /// Builds, when the scene starts, the walkable mesh from the scenery colliders (Unity's built-in
    /// navigation, no packages), so enemies and companion walk around the furniture.
    /// </summary>
    [DefaultExecutionOrder(-100)]
    public sealed class RoomNavigation : MonoBehaviour
    {
        public Bounds Area = new Bounds(new Vector3(0f, 2f, 11f), new Vector3(30f, 8f, 30f));
        public float AgentRadius = 0.55f;

        NavMeshDataInstance instance;

        void Awake()
        {
            var sources = new List<NavMeshBuildSource>();
            int scenery = ~(1 << LayerMask.NameToLayer("Ignore Raycast"));
            NavMeshBuilder.CollectSources(Area, scenery, NavMeshCollectGeometry.PhysicsColliders, 0,
                new List<NavMeshBuildMarkup>(), sources);

            NavMeshBuildSettings settings = NavMesh.GetSettingsByID(0);
            settings.agentRadius = AgentRadius;
            settings.agentHeight = 2f;
            NavMeshData data = NavMeshBuilder.BuildNavMeshData(settings, sources, Area, Vector3.zero, Quaternion.identity);
            instance = NavMesh.AddNavMeshData(data);
        }

        void OnDestroy() => instance.Remove();
    }
}

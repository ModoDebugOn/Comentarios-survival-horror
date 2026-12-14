using System.Collections.Generic;
using Comments.Infrastructure;
using Comments.Presentation;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;
using B = Comments.Editor.EscortSceneBuilder;

namespace Comments.Editor
{
    /// <summary>
    /// Builds Scenes/Gaze/Hallway: a room of the same mansion in half light, with a sheet of paper
    /// that is hard to see and a few other things the head may notice.
    /// </summary>
    public static class GazeSceneBuilder
    {
        const string ScenePath = "Assets/_Project/Scenes/Gaze/Hallway.unity";
        const float HalfWidth = 5f, Length = 16f, WallHeight = 4f;

        [MenuItem("Comments/Build Gaze Scene")]
        public static void Build()
        {
            B.EnsureFolder("Assets/_Project/Materials/Scene");
            B.EnsureFolder("Assets/_Project/Scenes/Gaze");
            var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            B.scenery = new GameObject("Scenery").transform;

            BuildLights();
            List<InterestMarker> points = BuildRoom();

            GameObject player = B.Character("Escolta", new Vector3(0f, 0f, 5.4f), 0f, out _);
            var playerMover = player.AddComponent<PlayerMover>();
            playerMover.Speed = 1.8f;
            var headView = player.AddComponent<HeadView>();
            headView.Head = Find(player.transform, "Head");

            var cameraObject = new GameObject("Main Camera") { tag = "MainCamera" };
            var camera = cameraObject.AddComponent<Camera>();
            camera.fieldOfView = 50f;
            camera.nearClipPlane = 0.1f;
            camera.clearFlags = CameraClearFlags.SolidColor;
            camera.backgroundColor = new Color(0.01f, 0.012f, 0.02f);
            cameraObject.AddComponent<AudioListener>();
            var follow = cameraObject.AddComponent<FollowCamera>();
            follow.Target = player.transform;
            follow.Distance = 5f;
            follow.Shoulder = 0.9f;
            follow.Snap();

            var game = new GameObject("Gaze");
            var presenter = game.AddComponent<GazePresenter>();
            presenter.Head = headView;
            var controller = game.AddComponent<GazeController>();
            controller.Input = game.AddComponent<EscortInputReader>();
            controller.Presenter = presenter;
            controller.Player = playerMover;
            controller.Follow = follow;
            controller.View = camera;
            controller.Points = points;

            var debugging = new GameObject("DebugLayers");
            var layers = debugging.AddComponent<DebugLayers>();
            var layersView = debugging.AddComponent<GazeLayersView>();
            layersView.Layers = layers;
            layersView.Material = B.DebugMaterial();
            layersView.Player = player.transform;
            controller.Layers = layers;
            presenter.Debugging = layersView;

            EditorSceneManager.SaveScene(scene, ScenePath);
            AssetDatabase.SaveAssets();
            Debug.Log("Gaze scene built: " + ScenePath);
        }

        static void BuildLights()
        {
            RenderSettings.ambientMode = AmbientMode.Flat;
            RenderSettings.ambientLight = new Color(0.38f, 0.43f, 0.55f);
            var moon = B.NewLight("Moon", null, new Vector3(0f, 8f, 0f), LightType.Directional,
                new Color(0.55f, 0.66f, 1f), 1.1f, 0f);
            moon.transform.rotation = Quaternion.Euler(52f, 30f, 0f);
            moon.shadows = LightShadows.Soft;
        }

        static List<InterestMarker> BuildRoom()
        {
            Material floorA = B.Mat("FloorA", new Color(0.34f, 0.22f, 0.15f));
            Material floorB = B.Mat("FloorB", new Color(0.27f, 0.17f, 0.12f));
            Material wall = B.Mat("Wall", new Color(0.30f, 0.34f, 0.40f));
            Material wood = B.Mat("Wood", new Color(0.20f, 0.12f, 0.07f));
            Material frame = B.Mat("Frame", new Color(0.55f, 0.42f, 0.16f));
            Material cloth = B.Mat("Sofa", new Color(0.12f, 0.27f, 0.22f));
            Material stone = B.Mat("Stone", new Color(0.52f, 0.52f, 0.55f));
            Material face = B.Mat("Portrait", new Color(0.50f, 0.38f, 0.30f));
            // Barely lighter than the wall behind it: the whole point is that you do not see it.
            Material paper = B.Mat("Paper", new Color(0.37f, 0.40f, 0.44f));

            for (int z = 0; z < 4; z++)
                B.Box("Floor", new Vector3(0f, -0.1f, z * 4f + 2f), new Vector3(HalfWidth * 2f, 0.2f, 4f), z % 2 == 0 ? floorA : floorB);
            B.Box("Rug", new Vector3(0f, 0.005f, 8f), new Vector3(3f, 0.01f, 12f), B.Mat("Rug", new Color(0.42f, 0.07f, 0.09f)), false);
            B.Box("BackWall", new Vector3(0f, WallHeight / 2f, -0.25f), new Vector3(HalfWidth * 2f + 1f, WallHeight, 0.5f), wall);
            B.Box("FarWall", new Vector3(0f, WallHeight / 2f, Length + 0.25f), new Vector3(HalfWidth * 2f + 1f, WallHeight, 0.5f), wall);
            for (int side = -1; side <= 1; side += 2)
                B.Box("Wall", new Vector3(side * (HalfWidth + 0.25f), WallHeight / 2f, Length / 2f), new Vector3(0.5f, WallHeight, Length), wall);

            // Furniture.
            B.Box("Shelf", new Vector3(-4.75f, 1.2f, 9f), new Vector3(0.5f, 0.1f, 2.4f), wood);
            B.Box("Cabinet", new Vector3(-4.6f, 0.5f, 9f), new Vector3(0.8f, 1f, 2.4f), wood);
            B.Box("Wardrobe", new Vector3(-4.5f, 1.4f, 13f), new Vector3(1f, 2.8f, 2f), wood);
            B.Box("Table", new Vector3(3.9f, 0.85f, 4.5f), new Vector3(1.4f, 0.12f, 1.8f), wood);
            B.Box("TableFoot", new Vector3(3.9f, 0.4f, 4.5f), new Vector3(0.8f, 0.8f, 1f), wood);
            B.Box("Armchair", new Vector3(-3.8f, 0.4f, 3.8f), new Vector3(1.2f, 0.8f, 1.2f), cloth);
            B.Box("ArmchairBack", new Vector3(-4.45f, 0.9f, 3.8f), new Vector3(0.3f, 1.4f, 1.2f), cloth);
            B.Box("Fireplace", new Vector3(0f, 0.9f, Length - 0.3f), new Vector3(2.8f, 1.8f, 0.6f), stone);
            B.Box("Hearth", new Vector3(0f, 0.6f, Length - 0.61f), new Vector3(1.6f, 1.1f, 0.05f), B.Mat("Soot", new Color(0.04f, 0.03f, 0.03f)), false);
            B.Candle(new Vector3(4.4f, 0f, 14.5f), wood);
            B.Candle(new Vector3(-4.4f, 0f, 1.2f), wood);

            var points = new List<InterestMarker>();

            // 1. The sheet, on the cabinet shelf: highest priority.
            NoteView sheet = B.BuildNote(new Vector3(-4.62f, 1.57f, 9f), Quaternion.Euler(0f, -90f, 0f), paper);
            InterestMarker note = Mark(sheet.gameObject, 5f, 2);
            note.Note = sheet;
            // The viewer's words, as written.
            note.Content = B.Note("Hallway", "Si mal no recuerdo, los survival horror cl\u00e1sicos como Resident Evil o Silent Hill, tambi\u00e9n giraban la cabeza en direcci\u00f3n a un objeto o punto de inter\u00e9s, al poder mezclarse con el fondo mucho m\u00e1s f\u00e1cilmente y perderse en \u00e9l", "@bandoneon_ar");
            points.Add(note);

            // 2. A music box on the table.
            GameObject musicBox = B.Box("MusicBox", new Vector3(3.7f, 1.06f, 4.5f), new Vector3(0.4f, 0.28f, 0.5f), frame, false);
            points.Add(Mark(musicBox, 3.5f, 1));

            // 3. A portrait further on.
            B.Box("PortraitFrame", new Vector3(HalfWidth - 0.05f, 2.2f, 11.5f), new Vector3(0.08f, 1.6f, 1.2f), frame, false);
            GameObject portrait = B.Box("Portrait", new Vector3(HalfWidth - 0.11f, 2.2f, 11.5f), new Vector3(0.05f, 1.36f, 0.96f), face, false);
            points.Add(Mark(portrait, 4.5f, 1));

            // 4. Something bright but unimportant: it loses against the rest.
            B.Box("Vase", new Vector3(1.9f, 1.95f, Length - 0.4f), new Vector3(0.24f, 0.4f, 0.24f), stone, false);
            var vase = new GameObject("VasePoint");
            vase.transform.position = new Vector3(1.9f, 1.95f, Length - 0.4f);
            points.Add(Mark(vase, 3.5f, 0));
            return points;
        }

        static InterestMarker Mark(GameObject thing, float radius, int priority)
        {
            var marker = thing.AddComponent<InterestMarker>();
            marker.Radius = radius;
            marker.Priority = priority;
            return marker;
        }

        static Transform Find(Transform root, string name)
        {
            foreach (Transform t in root.GetComponentsInChildren<Transform>())
                if (t.name == name) return t;
            throw new System.InvalidOperationException("No " + name + " under " + root.name);
        }
    }
}

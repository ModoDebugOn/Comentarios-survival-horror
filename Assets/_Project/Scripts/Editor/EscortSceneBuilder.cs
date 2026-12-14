using System.Collections.Generic;
using Comments.Infrastructure;
using Comments.Presentation;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.UI;

namespace Comments.Editor
{
    /// <summary>
    /// Builds Scenes/Escort/Escort from primitives: a mansion hall with columns and furniture to hide
    /// behind, a chest, the door at the far end and the capsules. Run it again after changing something.
    /// </summary>
    public static class EscortSceneBuilder
    {
        const string ScenePath = "Assets/_Project/Scenes/Escort/Escort.unity";
        const string MaterialFolder = "Assets/_Project/Materials/Scene";
        const string PrefabFolder = "Assets/_Project/Prefabs/Characters/";
        const int IgnoreRaycast = 2;
        const float HalfWidth = 11f, Length = 22f, WallHeight = 4.5f;

        internal static Transform scenery;

        [MenuItem("Comments/Build Escort Scene")]
        public static void Build()
        {
            EnsureFolder(MaterialFolder);
            EnsureFolder("Assets/_Project/Scenes/Escort");
            var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            scenery = new GameObject("Scenery").transform;

            BuildLights();
            BuildHall();
            Transform hideout = BuildChest(new Vector3(-10.3f, 0f, 4f), out Transform lid);
            Transform exit = new GameObject("Exit").transform;
            exit.position = new Vector3(0f, 0f, Length - 1.2f);


            // ---------- characters ----------
            GameObject player = Character("Escolta", new Vector3(0f, 0f, 4f), 0f, out _);
            var playerMover = player.AddComponent<PlayerMover>();
            GameObject her = Character("Violinista", new Vector3(-1.3f, 0f, 2.7f), 0f, out Transform herBody);
            her.GetComponent<WalkerMover>().Speed = 3.6f;
            her.GetComponent<WalkerMover>().TurnSpeed = 540f;
            var companionView = her.AddComponent<CompanionView>();
            companionView.Body = herBody;
            companionView.Lid = lid;

            var enemies = new List<EnemyActor>();
            var enemyViews = new List<EnemyView>();
            AddEnemy("Mayordomo", "Mayordomo", new Vector3(-7.5f, 0f, 13f),
                new[] { new Vector3(-7.5f, 0f, 19f), new Vector3(-2.5f, 0f, 16f), new Vector3(-7.5f, 0f, 9f) }, enemies, enemyViews);
            AddEnemy("Jardinero", "Jardinero", new Vector3(7.5f, 0f, 12f),
                new[] { new Vector3(7.5f, 0f, 18f), new Vector3(3f, 0f, 16f), new Vector3(7.5f, 0f, 8f) }, enemies, enemyViews);
            AddEnemy("Mayordomo", "Mayordomo 2", new Vector3(0f, 0f, 17.2f),
                new[] { new Vector3(-3f, 0f, 17.2f), new Vector3(3f, 0f, 17.2f) }, enemies, enemyViews);

            // ---------- torch and gun ----------
            Light torch = NewLight("Torch", player.transform, new Vector3(0.55f, 1f, 0.45f), LightType.Spot,
                new Color(1f, 0.9f, 0.68f), 40f, 14f);
            torch.spotAngle = 60f;
            torch.innerSpotAngle = 30f;
            torch.transform.localRotation = Quaternion.Euler(8f, 0f, 0f);
            torch.shadows = LightShadows.Soft;
            GunView gunView = BuildGun(player);

            // ---------- camera ----------
            var cameraObject = new GameObject("Main Camera") { tag = "MainCamera" };
            var camera = cameraObject.AddComponent<Camera>();
            camera.fieldOfView = 50f;
            camera.clearFlags = CameraClearFlags.SolidColor;
            camera.backgroundColor = new Color(0.01f, 0.012f, 0.02f);
            cameraObject.AddComponent<AudioListener>();
            var follow = cameraObject.AddComponent<FollowCamera>();
            follow.Target = player.transform;
            follow.RoomSize = new Vector2(HalfWidth * 2f, Length);
            follow.Snap();

            // ---------- wiring ----------
            var game = new GameObject("Escort");
            var input = game.AddComponent<EscortInputReader>();
            var presenter = game.AddComponent<EscortPresenter>();
            presenter.Companion = companionView;
            presenter.Gun = gunView;
            presenter.EndScreen = BuildEndScreen(camera);
            presenter.Enemies = enemyViews;

            var controller = game.AddComponent<EscortController>();
            controller.Input = input;
            controller.Presenter = presenter;
            controller.Player = playerMover;
            controller.Companion = her.GetComponent<WalkerMover>();
            controller.Follow = follow;
            controller.View = camera;
            controller.Crosshair = BuildCrosshair(camera);
            game.AddComponent<RoomNavigation>();
            controller.Exit = exit;
            controller.Hideout = hideout;
            controller.Note = BuildNote(new Vector3(0.5f, 0.935f, 8.9f), Quaternion.Euler(90f, 12f, 0f),
                Mat("NotePaper", new Color(0.62f, 0.58f, 0.47f)));
            // The viewer's words, as written.
            controller.NoteText = Note("Escort", "Hacer qu\u00e9 los aliados sean invisibles fue la mejor decisi\u00f3n del mundo, por m\u00e1s qu\u00e9 se vea raro.\nS\u00ed alguien juego a resident evil 4 sabr\u00e1 de lo qu\u00e9 habl\u00f3, o cualquier juego qu\u00e9 te ponga de escolta.", "@david503bargas");
            controller.Enemies = enemies;

            var debugging = new GameObject("DebugLayers");
            var layers = debugging.AddComponent<DebugLayers>();
            var layersView = debugging.AddComponent<EscortLayersView>();
            layersView.Layers = layers;
            layersView.Material = DebugMaterial();
            layersView.Companion = her.transform;
            foreach (EnemyActor enemy in enemies) layersView.Enemies.Add(enemy.Mover.transform);
            controller.Layers = layers;
            presenter.Debugging = layersView;

            EditorSceneManager.SaveScene(scene, ScenePath);
            AssetDatabase.SaveAssets();
            Debug.Log("Escort scene built: " + ScenePath);
        }

        static void BuildLights()
        {
            RenderSettings.ambientMode = AmbientMode.Flat;
            RenderSettings.ambientLight = new Color(0.34f, 0.39f, 0.52f);
            var moon = NewLight("Moon", null, new Vector3(0f, 10f, 0f), LightType.Directional,
                new Color(0.55f, 0.66f, 1f), 1.1f, 0f);
            moon.transform.rotation = Quaternion.Euler(55f, -35f, 0f);
            moon.shadows = LightShadows.Soft;
        }

        static void BuildHall()
        {
            Material floorA = Mat("FloorA", new Color(0.34f, 0.22f, 0.15f));
            Material floorB = Mat("FloorB", new Color(0.27f, 0.17f, 0.12f));
            Material rug = Mat("Rug", new Color(0.42f, 0.07f, 0.09f));
            Material wall = Mat("Wall", new Color(0.30f, 0.34f, 0.40f));
            Material wood = Mat("Wood", new Color(0.20f, 0.12f, 0.07f));
            Material stone = Mat("Stone", new Color(0.52f, 0.52f, 0.55f));
            Material cloth = Mat("Sofa", new Color(0.12f, 0.27f, 0.22f));
            Material frame = Mat("Frame", new Color(0.55f, 0.42f, 0.16f));
            Material canvas = Mat("Canvas", new Color(0.08f, 0.11f, 0.12f));

            // Floor in tiles, so each one gets its own nearby lights.
            float tileX = HalfWidth * 2f / 4f, tileZ = Length / 4f;
            for (int x = 0; x < 4; x++)
                for (int z = 0; z < 4; z++)
                    Box("Floor", new Vector3(-HalfWidth + tileX * (x + 0.5f), -0.1f, tileZ * (z + 0.5f)),
                        new Vector3(tileX, 0.2f, tileZ), (x + z) % 2 == 0 ? floorA : floorB);
            Box("Rug", new Vector3(0f, 0.005f, 11f), new Vector3(9f, 0.01f, 14f), rug, false);

            float mid = Length / 2f;
            Box("BackWall", new Vector3(0f, WallHeight / 2f, -0.25f), new Vector3(HalfWidth * 2f + 1f, WallHeight, 0.5f), wall);
            Box("FarWall", new Vector3(0f, WallHeight / 2f, Length + 0.25f), new Vector3(HalfWidth * 2f + 1f, WallHeight, 0.5f), wall);
            for (int side = -1; side <= 1; side += 2)
            {
                Box("Wall", new Vector3(side * (HalfWidth + 0.25f), WallHeight / 2f, mid), new Vector3(0.5f, WallHeight, Length), wall);
                Box("Skirting", new Vector3(side * (HalfWidth - 0.03f), 0.25f, mid), new Vector3(0.08f, 0.5f, Length), wood, false);
                for (int i = 0; i < 4; i++)
                {
                    float z = 2.5f + i * 5.5f;
                    Box("PictureFrame", new Vector3(side * (HalfWidth - 0.05f), 2.4f, z), new Vector3(0.08f, 1.4f, 1.1f), frame, false);
                    Box("Picture", new Vector3(side * (HalfWidth - 0.11f), 2.4f, z), new Vector3(0.05f, 1.18f, 0.88f), canvas, false);
                }
            }

            Box("Door", new Vector3(0f, 1.5f, Length - 0.02f), new Vector3(2.6f, 3f, 0.1f), wood);
            Box("DoorFrame", new Vector3(0f, 3.1f, Length - 0.05f), new Vector3(3f, 0.22f, 0.14f), frame, false);
            Box("DoorKnob", new Vector3(0.9f, 1.3f, Length - 0.12f), new Vector3(0.16f, 0.16f, 0.1f), frame, false);

            // Cover: what is taller than the eyes (1.2 m) blocks the view; tables and sofas do not.
            foreach (float x in new[] { -5.5f, 5.5f })
                foreach (float z in new[] { 7f, 15f })
                {
                    Box("Column", new Vector3(x, WallHeight / 2f, z), new Vector3(1f, WallHeight, 1f), stone);
                    Box("ColumnBase", new Vector3(x, 0.15f, z), new Vector3(1.3f, 0.3f, 1.3f), stone, false);
                }
            Box("Table", new Vector3(0f, 0.85f, 11f), new Vector3(2f, 0.14f, 5.5f), wood);
            Box("TableFoot", new Vector3(0f, 0.4f, 11f), new Vector3(1.2f, 0.8f, 4.5f), wood);
            foreach (float x in new[] { -9f, 9f })
            {
                Box("Sofa", new Vector3(x, 0.35f, 12f), new Vector3(1.1f, 0.7f, 3.4f), cloth);
                Box("SofaBack", new Vector3(x + Mathf.Sign(x) * 0.6f, 0.75f, 12f), new Vector3(0.3f, 1f, 3.4f), cloth);
            }
            Box("Wardrobe", new Vector3(-10.5f, 1.4f, 17f), new Vector3(1f, 2.8f, 2.4f), wood);
            Box("Wardrobe", new Vector3(10.5f, 1.4f, 5f), new Vector3(1f, 2.8f, 2.4f), wood);
            Box("Bookshelf", new Vector3(-4f, 1.4f, 19.5f), new Vector3(3f, 2.8f, 0.8f), wood);
            Box("Bookshelf", new Vector3(4f, 1.4f, 19.5f), new Vector3(3f, 2.8f, 0.8f), wood);
            Box("Screen", new Vector3(3.5f, 1.1f, 4.5f), new Vector3(2.4f, 2.2f, 0.3f), cloth);

            Candle(new Vector3(-8.5f, 0f, 1.5f), wood);
            Candle(new Vector3(8.5f, 0f, 1.5f), wood);
            Candle(new Vector3(-10.3f, 0f, 9f), wood);
            Candle(new Vector3(10.3f, 0f, 9f), wood);
            Candle(new Vector3(10.3f, 0f, 18f), wood);
            Candle(new Vector3(-2.2f, 0f, 21f), wood);
            Candle(new Vector3(2.2f, 0f, 21f), wood);
            NewLight("Chandelier", scenery, new Vector3(0f, 4f, 11f), LightType.Point, new Color(1f, 0.72f, 0.42f), 14f, 14f);
        }

        internal static void Candle(Vector3 at, Material stand)
        {
            Box("CandleStand", at + new Vector3(0f, 0.45f, 0f), new Vector3(0.45f, 0.9f, 0.45f), stand);
            Box("Wax", at + new Vector3(0f, 1.02f, 0f), new Vector3(0.1f, 0.24f, 0.1f), Mat("Wax", new Color(0.85f, 0.82f, 0.7f)), false);
            Material flame = Mat("Flame", new Color(1f, 0.55f, 0.12f), new Color(3f, 1.4f, 0.3f));
            Box("Flame", at + new Vector3(0f, 1.2f, 0f), new Vector3(0.08f, 0.14f, 0.08f), flame, false);
            NewLight("CandleLight", scenery, at + new Vector3(0f, 1.5f, 0f), LightType.Point, new Color(1f, 0.6f, 0.25f), 4f, 6f);
        }

        static Transform BuildChest(Vector3 at, out Transform lid)
        {
            Material wood = Mat("Chest", new Color(0.30f, 0.17f, 0.07f));
            Material metal = Mat("Frame", new Color(0.55f, 0.42f, 0.16f));
            // No colliders: she walks into it.
            Box("ChestBase", at + new Vector3(0f, 0.35f, 0f), new Vector3(1f, 0.7f, 1.5f), wood, false);
            Box("ChestBand", at + new Vector3(0f, 0.55f, 0f), new Vector3(1.04f, 0.12f, 1.54f), metal, false);

            var hinge = new GameObject("ChestHinge").transform;
            hinge.SetParent(scenery);
            hinge.SetPositionAndRotation(at + new Vector3(-0.5f, 0.7f, 0f), Quaternion.Euler(0f, 90f, 0f));
            lid = new GameObject("Lid").transform;
            lid.SetParent(hinge, false);
            lid.localRotation = Quaternion.Euler(-70f, 0f, 0f);
            GameObject top = Box("LidTop", Vector3.zero, Vector3.one, wood, false);
            top.transform.SetParent(lid, false);
            top.transform.localPosition = new Vector3(0f, 0.08f, 0.5f);
            top.transform.localScale = new Vector3(1.5f, 0.16f, 1f);

            var hideout = new GameObject("Hideout").transform;
            hideout.position = at;
            return hideout;
        }

        /// <summary>Root on the floor with the controller; "Body" for the view to tilt; the capsule inside.</summary>
        internal static GameObject Character(string prefabName, Vector3 at, float yaw, out Transform body)
        {
            var root = new GameObject(prefabName);
            root.transform.SetPositionAndRotation(at, Quaternion.Euler(0f, yaw, 0f));
            body = new GameObject("Body").transform;
            body.SetParent(root.transform, false);

            var prefab = AssetDatabase.LoadAssetAtPath<GameObject>(PrefabFolder + prefabName + ".prefab");
            var model = (GameObject)PrefabUtility.InstantiatePrefab(prefab);
            model.transform.SetParent(body, false);
            model.transform.localPosition = Vector3.up;
            foreach (Collider c in model.GetComponentsInChildren<Collider>()) Object.DestroyImmediate(c);

            var controller = root.AddComponent<CharacterController>();
            controller.center = Vector3.up;
            controller.height = 2f;
            controller.radius = 0.48f;
            root.AddComponent<WalkerMover>();
            foreach (Transform t in root.GetComponentsInChildren<Transform>()) t.gameObject.layer = IgnoreRaycast;
            return root;
        }

        static void AddEnemy(string prefabName, string sceneName, Vector3 at, Vector3[] route, List<EnemyActor> actors, List<EnemyView> views)
        {
            Vector3 way = route[0] - at;
            GameObject enemy = Character(prefabName, at, Mathf.Atan2(way.x, way.z) * Mathf.Rad2Deg, out Transform body);
            enemy.name = sceneName;
            var view = enemy.AddComponent<EnemyView>();
            view.Body = body;
            views.Add(view);
            actors.Add(new EnemyActor { Mover = enemy.GetComponent<WalkerMover>(), Route = route });
        }

        static GunView BuildGun(GameObject player)
        {
            Material metal = Mat("Gun", new Color(0.10f, 0.11f, 0.13f));
            var gun = new GameObject("Gun").transform;
            gun.SetParent(player.transform, false);
            gun.localPosition = new Vector3(0.35f, 1.15f, 0.65f);
            Part(gun, new Vector3(0f, 0f, 0.1f), new Vector3(0.14f, 0.16f, 0.45f), metal);
            Part(gun, new Vector3(0f, -0.15f, -0.05f), new Vector3(0.12f, 0.24f, 0.14f), metal);
            var muzzle = new GameObject("Muzzle").transform;
            muzzle.SetParent(gun, false);
            muzzle.localPosition = new Vector3(0f, 0f, 0.36f);

            var trace = new GameObject("Trace").AddComponent<LineRenderer>();
            trace.sharedMaterial = Mat("Trace", new Color(1f, 0.85f, 0.5f), new Color(3f, 2.2f, 0.9f));
            trace.widthMultiplier = 0.05f;
            trace.positionCount = 2;
            trace.shadowCastingMode = ShadowCastingMode.Off;
            trace.enabled = false;

            Light flash = NewLight("Flash", muzzle, Vector3.zero, LightType.Point, new Color(1f, 0.8f, 0.45f), 12f, 7f);
            flash.enabled = false;

            var view = player.AddComponent<GunView>();
            view.Gun = gun.gameObject;
            view.Muzzle = muzzle;
            view.Trace = trace;
            view.Flash = flash;
            gun.gameObject.SetActive(false);
            return view;
        }

        static void Part(Transform parent, Vector3 position, Vector3 size, Material material)
        {
            GameObject part = Box("Part", Vector3.zero, size, material, false);
            part.transform.SetParent(parent, false);
            part.transform.localPosition = position;
        }

        /// <summary>Unlit, see-through and coloured by vertex.</summary>
        internal static Material DebugMaterial()
        {
            string path = MaterialFolder + "/DebugDraw.mat";
            var material = AssetDatabase.LoadAssetAtPath<Material>(path);
            if (material != null) return material;
            material = new Material(Shader.Find("Sprites/Default"));
            AssetDatabase.CreateAsset(material, path);
            return material;
        }

        internal static NoteContent Note(string name, string text, string signature)
        {
            EnsureFolder("Assets/_Project/ScriptableObjects/Notes");
            string path = "Assets/_Project/ScriptableObjects/Notes/" + name + ".asset";
            var note = AssetDatabase.LoadAssetAtPath<NoteContent>(path);
            if (note != null) return note;
            note = ScriptableObject.CreateInstance<NoteContent>();
            note.Text = text;
            note.Signature = signature;
            AssetDatabase.CreateAsset(note, path);
            return note;
        }

        /// <summary>A sheet with its (still empty) text: the root moves, the paper and the label are inside.</summary>
        internal static NoteView BuildNote(Vector3 position, Quaternion rotation, Material resting)
        {
            var root = new GameObject("Sheet");
            root.transform.SetPositionAndRotation(position, rotation);
            var view = root.AddComponent<NoteView>();

            GameObject paper = Box("Paper", Vector3.zero, Vector3.one, resting, false);
            paper.transform.SetParent(root.transform, false);
            paper.transform.localPosition = new Vector3(0f, 0f, 0.004f);
            paper.transform.localScale = new Vector3(view.Size.x, view.Size.y, 0.006f);

            var label = new GameObject("Label").AddComponent<TextMesh>();
            label.transform.SetParent(root.transform, false);
            label.transform.localPosition = new Vector3(-view.Size.x * 0.44f, view.Size.y * 0.42f, -0.006f);
            var font = AssetDatabase.LoadAssetAtPath<Font>("Assets/_Project/Fonts/CourierPrime-Regular.ttf");
            label.font = font;
            label.GetComponent<MeshRenderer>().sharedMaterial = font.material;
            label.anchor = TextAnchor.UpperLeft;
            label.fontSize = 96;
            // TextMesh: the letter is fontSize * characterSize / 10 metres; its advance is 0.6 of that.
            label.characterSize = view.Size.x * 0.88f / (view.Columns * 0.6f) * 10f / label.fontSize;
            label.color = new Color(0.12f, 0.08f, 0.06f);

            var sound = root.AddComponent<AudioSource>();
            sound.playOnAwake = false;

            var reading = Mat("NoteReading", new Color(0.93f, 0.89f, 0.76f));
            reading.shader = Shader.Find("Universal Render Pipeline/Unlit");
            reading.SetColor("_BaseColor", new Color(0.93f, 0.89f, 0.76f));

            view.Paper = paper.GetComponent<Renderer>();
            view.ReadingPaper = reading;
            view.Label = label;
            view.Sound = sound;
            return view;
        }

        /// <summary>Drawn by the camera, not over the screen: a recording only gets what a camera draws.</summary>
        static void DrawnBy(GameObject canvasObject, Camera camera)
        {
            var canvas = canvasObject.GetComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceCamera;
            canvas.worldCamera = camera;
            canvas.planeDistance = camera.nearClipPlane + 0.05f;
        }

        static CrosshairView BuildCrosshair(Camera camera)
        {
            var canvasObject = new GameObject("Crosshair", typeof(Canvas));
            DrawnBy(canvasObject, camera);
            var cross = new GameObject("Cross", typeof(RectTransform));
            cross.transform.SetParent(canvasObject.transform, false);
            foreach (Vector2 size in new[] { new Vector2(22f, 3f), new Vector2(3f, 22f) })
            {
                var bar = new GameObject("Bar", typeof(Image));
                bar.transform.SetParent(cross.transform, false);
                bar.GetComponent<Image>().color = new Color(1f, 1f, 1f, 0.85f);
                bar.GetComponent<RectTransform>().sizeDelta = size;
            }
            var view = canvasObject.AddComponent<CrosshairView>();
            view.Cross = cross;
            cross.SetActive(false);
            return view;
        }

        static EndScreenView BuildEndScreen(Camera camera)
        {
            var canvasObject = new GameObject("EndScreen", typeof(Canvas), typeof(CanvasGroup));
            DrawnBy(canvasObject, camera);
            var group = canvasObject.GetComponent<CanvasGroup>();
            group.alpha = 0f;
            group.blocksRaycasts = false;
            var black = new GameObject("Black", typeof(Image));
            black.transform.SetParent(canvasObject.transform, false);
            black.GetComponent<Image>().color = Color.black;
            var rect = black.GetComponent<RectTransform>();
            rect.anchorMin = Vector2.zero;
            rect.anchorMax = Vector2.one;
            rect.offsetMin = rect.offsetMax = Vector2.zero;
            return canvasObject.AddComponent<EndScreenView>();
        }

        internal static GameObject Box(string name, Vector3 position, Vector3 size, Material material, bool solid = true)
        {
            GameObject box = GameObject.CreatePrimitive(PrimitiveType.Cube);
            box.name = name;
            box.transform.SetParent(scenery);
            box.transform.position = position;
            box.transform.localScale = size;
            box.GetComponent<MeshRenderer>().sharedMaterial = material;
            if (!solid) Object.DestroyImmediate(box.GetComponent<Collider>());
            return box;
        }

        internal static Light NewLight(string name, Transform parent, Vector3 position, LightType type, Color colour, float intensity, float range)
        {
            var light = new GameObject(name).AddComponent<Light>();
            light.transform.SetParent(parent, false);
            light.transform.localPosition = position;
            light.type = type;
            light.color = colour;
            light.intensity = intensity;
            if (range > 0f) light.range = range;
            return light;
        }

        internal static Material Mat(string name, Color colour, Color? glow = null)
        {
            string path = MaterialFolder + "/" + name + ".mat";
            var material = AssetDatabase.LoadAssetAtPath<Material>(path);
            if (material == null)
            {
                material = new Material(Shader.Find("Universal Render Pipeline/Lit"));
                AssetDatabase.CreateAsset(material, path);
            }
            material.SetColor("_BaseColor", colour);
            material.SetFloat("_Smoothness", 0.15f);
            if (glow.HasValue)
            {
                material.EnableKeyword("_EMISSION");
                material.SetColor("_EmissionColor", glow.Value);
            }
            EditorUtility.SetDirty(material);
            return material;
        }

        internal static void EnsureFolder(string path)
        {
            if (AssetDatabase.IsValidFolder(path)) return;
            int slash = path.LastIndexOf('/');
            EnsureFolder(path.Substring(0, slash));
            AssetDatabase.CreateFolder(path.Substring(0, slash), path.Substring(slash + 1));
        }
    }
}

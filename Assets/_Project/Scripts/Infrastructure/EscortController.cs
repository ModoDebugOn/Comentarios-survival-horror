using System;
using System.Collections.Generic;
using Comments.Application;
using Comments.Presentation;
using UnityEngine;

namespace Comments.Infrastructure
{
    /// <summary>One enemy of the scene and the round it walks.</summary>
    [Serializable]
    public sealed class EnemyActor
    {
        public WalkerMover Mover;
        public Vector3[] Route;
        public float PatrolSpeed = 1.3f;
        public float ChaseSpeed = 2.6f;
        public float CarrySpeed = 2f;
    }

    /// <summary>
    /// Composition root of the escort scene: each frame it reads the input and where everybody is,
    /// asks the use cases and moves the characters where they say.
    /// </summary>
    public sealed class EscortController : MonoBehaviour
    {
        public EscortTuning Tuning = new EscortTuning();
        public EscortInputReader Input;
        public EscortPresenter Presenter;
        public PlayerMover Player;
        public WalkerMover Companion;
        public FollowCamera Follow;
        public Camera View;
        public CrosshairView Crosshair;
        public Transform Exit;
        public Transform Hideout;
        public NoteView Note;
        public DebugLayers Layers;
        public NoteContent NoteText;
        public float ReadReach = 2.5f;
        public List<EnemyActor> Enemies = new List<EnemyActor>();

        public bool IsInvisible => game != null && game.IsInvisible;
        public bool IsOver => game != null && game.IsOver;

        public void ToggleInvisible() => game.ToggleInvisible();

        EscortGame game;
        RunEscort run;
        GiveOrder order;
        Shoot shoot;

        readonly List<(Vector3 position, float yaw)> starts = new List<(Vector3, float)>();
        CompanionMood mood;
        bool released;
        bool reading;

        void Awake()
        {
            var setups = new List<EnemySetup>();
            for (int i = 0; i < Enemies.Count; i++)
            {
                var route = new List<Point>();
                foreach (Vector3 p in Enemies[i].Route) route.Add(ToPoint(p));
                setups.Add(new EnemySetup { Id = i, Route = route });
            }

            var world = new PhysicsLineOfSight();
            game = new EscortGame(Tuning, ToPoint(Exit.position), setups, new[] { ToPoint(Hideout.position) }, Presenter);
            run = new RunEscort(game, world);
            order = new GiveOrder(game);
            shoot = new Shoot(game, world);
            Presenter.CompanionReleased += () => released = true;

            Remember(Player.transform);
            Remember(Companion.transform);
            foreach (EnemyActor enemy in Enemies) Remember(enemy.Mover.transform);
        }

        void Update()
        {
            if (Input.RestartPressed) Restart();
            if (Input.AllLayersPressed) Layers.ToggleAll();
            if (Input.LayerPressed >= 0) Layers.Toggle(Input.LayerPressed);
            if (Input.ExaminePressed) ToggleNote();
            // While the note is up everything waits: nobody takes her while the viewer reads.
            if (reading) return;
            if (Input.InvisiblePressed) game.ToggleInvisible();
            if (Input.OverheadPressed) Follow.ToggleOverhead();
            UpdateCursor();
            Follow.Look(Cursor.lockState == CursorLockMode.Locked ? Input.LookDelta : Vector2.zero);

            float seconds = Time.deltaTime;
            Vector3? aim = Input.AimHeld && !game.IsOver ? AimPoint() : null;
            Follow.SetAiming(aim.HasValue);
            Crosshair.SetShown(aim.HasValue && !Follow.Overhead);
            Presenter.Gun.SetDrawn(aim.HasValue);

            if (!game.IsOver)
            {
                // The keys are relative to where the camera looks.
                Vector3 move = Quaternion.Euler(0f, Follow.Yaw, 0f) * new Vector3(Input.Move.x, 0f, Input.Move.y);
                Player.Move(new Vector2(move.x, move.z), aim, seconds);
                if (Input.OrderPressed) order.ToggleFollowWait();
                if (Input.HidePressed) order.ToggleHide(ToPoint(Player.transform.position));
                if (Input.FirePressed && aim.HasValue) Fire(aim.Value);
                if (released) DropCompanion();
            }

            EscortState state = run.Step(Read(aim.HasValue), seconds);
            mood = state.Mood;
            if (!state.IsOver) Apply(state, seconds);
        }

        /// <summary>The bullet goes to where the sight is, even if he has not finished turning.</summary>
        void Fire(Vector3 aim)
        {
            Vector3 way = aim - Player.transform.position;
            float yaw = Mathf.Atan2(way.x, way.z) * Mathf.Rad2Deg;
            Player.transform.rotation = Quaternion.Euler(0f, yaw, 0f);
            shoot.Fire(ToPoint(Player.transform.position), yaw);
        }

        /// <summary>The mouse is captured to turn the camera; Esc or the high view free it.</summary>
        void UpdateCursor()
        {
            if (Input.ReleasePressed || Follow.Overhead) Cursor.lockState = CursorLockMode.None;
            else if (Input.ClickPressed || Input.AimHeld) Cursor.lockState = CursorLockMode.Locked;
        }

        EscortInput Read(bool isAiming)
        {
            var poses = new List<EnemyPose>(Enemies.Count);
            for (int i = 0; i < Enemies.Count; i++)
            {
                Transform t = Enemies[i].Mover.transform;
                poses.Add(new EnemyPose(i, ToPoint(t.position), t.eulerAngles.y));
            }
            return new EscortInput
            {
                Player = ToPoint(Player.transform.position),
                PlayerFacing = Player.transform.eulerAngles.y,
                IsAiming = isAiming,
                Companion = ToPoint(Companion.transform.position),
                Enemies = poses,
            };
        }

        void Apply(EscortState state, float seconds)
        {
            foreach (EnemyData data in state.Enemies)
            {
                EnemyActor enemy = Enemies[data.Id];
                enemy.Mover.Speed = data.Activity == EnemyActivity.Carrying ? enemy.CarrySpeed
                    : data.Activity == EnemyActivity.Chasing ? enemy.ChaseSpeed
                    : enemy.PatrolSpeed;
                enemy.Mover.WalkTo(ToVector(data.Destination), seconds);
            }

            bool carried = state.Mood == CompanionMood.Carried;
            Companion.Solid = !carried && state.Mood != CompanionMood.Hidden;
            if (carried)
            {
                foreach (EnemyData data in state.Enemies)
                {
                    if (data.Activity != EnemyActivity.Carrying) continue;
                    Transform carrier = Enemies[data.Id].Mover.transform;
                    Companion.Teleport(carrier.position, carrier.eulerAngles.y);
                }
            }
            else if (state.Mood == CompanionMood.Hidden)
                Companion.Teleport(Hideout.position, 180f);
            else
                Companion.WalkTo(ToVector(state.CompanionDestination), seconds);
        }

        /// <summary>Dropped by her carrier, she lands a step towards the player.</summary>
        void DropCompanion()
        {
            released = false;
            if (mood != CompanionMood.Carried) return;
            Vector3 from = Companion.transform.position;
            Vector3 aside = (Player.transform.position - from).normalized;
            Companion.Solid = true;
            Companion.Teleport(from + aside, Companion.transform.eulerAngles.y);
        }

        /// <summary>
        /// In third person, whatever is in the middle of the screen; in the high view, where the pointer is.
        /// </summary>
        Vector3? AimPoint()
        {
            if (DemoInput.Scripted != null) return DemoInput.Scripted.AimAt;

            if (Follow.Overhead)
            {
                var ground = new Plane(Vector3.up, new Vector3(0f, 1f, 0f));
                Ray pointer = View.ScreenPointToRay(Input.Pointer);
                return ground.Raycast(pointer, out float at) ? pointer.GetPoint(at) : (Vector3?)null;
            }

            Ray ray = View.ViewportPointToRay(new Vector3(0.5f, 0.5f, 0f));
            // Only what is beyond the escort counts, not what is between him and the camera.
            float beyond = Vector3.Dot(Player.transform.position - ray.origin, ray.direction) + 1f;
            var from = new Ray(ray.GetPoint(beyond), ray.direction);
            return Physics.Raycast(from, out RaycastHit hit, 30f, ~0, QueryTriggerInteraction.Ignore)
                ? hit.point
                : from.GetPoint(12f);
        }

        public void ToggleNote()
        {
            if (reading)
            {
                reading = false;
                Note.Put();
                return;
            }
            Vector3 way = Note.transform.position - Player.transform.position;
            way.y = 0f;
            if (game.IsOver || way.magnitude > ReadReach) return;
            reading = true;
            Crosshair.SetShown(false);
            Presenter.Gun.SetDrawn(false);
            Note.Take(View, NoteText.Text, NoteText.Signature);
        }

        public void Restart()
        {
            if (reading) ToggleNote();
            var movers = new List<WalkerMover> { Player.GetComponent<WalkerMover>(), Companion };
            foreach (EnemyActor enemy in Enemies) movers.Add(enemy.Mover);
            for (int i = 0; i < movers.Count; i++)
            {
                movers[i].Solid = true;
                movers[i].Teleport(starts[i].position, starts[i].yaw);
            }
            game.Restart(ToPoint(starts[1].position));
            mood = CompanionMood.Following;
            released = false;
            Presenter.EndScreen.SetShown(false);
            Follow.Snap();
            Crosshair.SetShown(false);
        }

        void Remember(Transform t) => starts.Add((t.position, t.eulerAngles.y));

        static Point ToPoint(Vector3 v) => new Point(v.x, v.y, v.z);
        static Vector3 ToVector(Point p) => new Vector3(p.X, p.Y, p.Z);
    }
}

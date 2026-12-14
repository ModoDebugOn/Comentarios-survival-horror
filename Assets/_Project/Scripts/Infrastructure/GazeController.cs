using System.Collections.Generic;
using Comments.Application;
using Comments.Presentation;
using UnityEngine;

namespace Comments.Infrastructure
{
    /// <summary>
    /// Composition root of the hallway scene: moves the escort, asks where his head looks and lets
    /// him examine what he is looking at. V turns the hint off to walk the same way without it.
    /// </summary>
    public sealed class GazeController : MonoBehaviour
    {
        public EscortInputReader Input;
        public GazePresenter Presenter;
        public PlayerMover Player;
        public FollowCamera Follow;
        public Camera View;
        public DebugLayers Layers;
        public List<InterestMarker> Points = new List<InterestMarker>();

        public float AttentionAngle = 110f;
        public float NeckLimit = 70f;
        public float TurnSpeed = 160f;
        public float ExamineReach = 2.5f;
        public bool TurnOn = true;

        UpdateGaze gaze;
        InterestMarker examined;
        Vector3 startPosition;
        Quaternion startRotation;
        // Where each object rests: a sheet taken to the camera is still "there" for the head.
        readonly List<Vector3> places = new List<Vector3>();

        public GazeState State { get; private set; }

        void Awake()
        {
            gaze = new UpdateGaze(Presenter);
            startPosition = Player.transform.position;
            startRotation = Player.transform.rotation;
            foreach (InterestMarker point in Points) places.Add(point.transform.position);
        }

        void Update()
        {
            if (Input.RestartPressed) Restart();
            if (Input.AllLayersPressed) Layers.ToggleAll();
            if (Input.LayerPressed >= 0) Layers.Toggle(Input.LayerPressed);
            if (Input.InvisiblePressed) TurnOn = !TurnOn;
            if (Input.OverheadPressed) Follow.ToggleFront();

            if (Input.ReleasePressed) Cursor.lockState = CursorLockMode.None;
            else if (Input.ClickPressed) Cursor.lockState = CursorLockMode.Locked;
            // Reading, the camera stays still.
            Follow.Look(Cursor.lockState == CursorLockMode.Locked && examined == null ? Input.LookDelta : Vector2.zero);

            float seconds = Time.deltaTime;
            // Reading a note, he stands still.
            if (examined == null)
            {
                Vector3 move = Quaternion.Euler(0f, Follow.Yaw, 0f) * new Vector3(Input.Move.x, 0f, Input.Move.y);
                Player.Move(new Vector2(move.x, move.z), null, seconds);
            }

            var points = new List<PointData>(Points.Count);
            for (int i = 0; i < Points.Count; i++)
            {
                Vector3 p = places[i];
                points.Add(new PointData(i, new Point(p.x, p.y, p.z), Points[i].Radius, Points[i].Priority));
            }
            Vector3 at = Player.transform.position;
            State = gaze.Step(new GazeInput
            {
                Head = new Point(at.x, at.y, at.z),
                Facing = Player.transform.eulerAngles.y,
                TurnOn = TurnOn,
                AttentionAngle = AttentionAngle,
                NeckLimit = NeckLimit,
                TurnSpeed = TurnSpeed,
                Points = points,
            }, seconds);

            if (Input.ExaminePressed) Examine();
        }

        /// <summary>Takes a closer look at the nearest examinable object, or puts it back.</summary>
        public void Examine()
        {
            if (examined != null)
            {
                examined.Note.Put();
                examined = null;
                return;
            }

            foreach (InterestMarker point in Points)
            {
                if (point.Note == null) continue;
                Vector3 way = point.transform.position - Player.transform.position;
                way.y = 0f;
                if (way.magnitude > ExamineReach) continue;
                examined = point;
                point.Note.Take(View, point.Content.Text, point.Content.Signature);
                return;
            }
        }

        public void Restart()
        {
            if (examined != null) Examine();
            Player.GetComponent<WalkerMover>().Teleport(startPosition, startRotation.eulerAngles.y);
            gaze.Reset();
            TurnOn = true;
            Follow.Snap();
        }
    }
}

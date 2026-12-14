using System.Collections.Generic;
using Comments.Application;
using Comments.Presentation;
using UnityEngine;

namespace Comments.Infrastructure
{
    /// <summary>Takes what the gaze reports to the view.</summary>
    public sealed class GazePresenter : MonoBehaviour, IGazeOutput
    {
        public HeadView Head;
        public GazeLayersView Debugging;

        public void OnTargetChanged(GazeState state) { }

        public void OnUpdate(GazeState state)
        {
            Head.Show(state.HeadAngle);

            var marks = new List<GazeMark>(state.Points.Count);
            foreach (PointData p in state.Points)
                marks.Add(new GazeMark
                {
                    Position = new Vector3(p.Position.X, p.Position.Y, p.Position.Z),
                    Radius = p.Radius,
                    Priority = p.Priority,
                    Chosen = state.HasTarget && state.Target.Id == p.Id,
                });
            Debugging.Show(marks, state.NeckLimit, state.AttentionAngle);
        }
    }
}

using System.Collections.Generic;
using Comments.Domain;

namespace Comments.Application
{
    /// <summary>Use case: chooses what the head looks at and turns it a little towards it.</summary>
    public sealed class UpdateGaze
    {
        readonly IGazeOutput output;
        readonly HeadTurn head = new HeadTurn();
        int? lastTarget;

        public UpdateGaze(IGazeOutput output) => this.output = output;

        public GazeState Step(GazeInput input, float seconds)
        {
            Position at = input.Head.ToDomain();
            var points = new List<InterestPoint>(input.Points.Count);
            foreach (PointData p in input.Points)
                points.Add(new InterestPoint(p.Id, p.Position.ToDomain(), p.Radius, p.Priority));

            InterestPoint chosen = input.TurnOn ? GazeRule.Choose(at, input.Facing, input.AttentionAngle, points) : null;
            float wanted = chosen != null ? Angles.Delta(input.Facing, at.HeadingTo(chosen.Position)) : 0f;
            head.Step(wanted, input.NeckLimit, input.TurnSpeed, seconds);

            PointData target = default;
            if (chosen != null)
                foreach (PointData p in input.Points)
                    if (p.Id == chosen.Id) target = p;

            var state = new GazeState(head.Angle, chosen != null, target, input.TurnOn,
                                      input.AttentionAngle, input.NeckLimit, input.Points);
            if (chosen?.Id != lastTarget)
            {
                lastTarget = chosen?.Id;
                output.OnTargetChanged(state);
            }
            output.OnUpdate(state);
            return state;
        }

        public void Reset()
        {
            head.Reset();
            lastTarget = null;
        }
    }
}

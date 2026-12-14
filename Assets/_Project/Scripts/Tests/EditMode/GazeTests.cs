using Comments.Application;
using NUnit.Framework;

namespace Comments.Tests
{
    public sealed class GazeTests
    {
        sealed class Log : IGazeOutput
        {
            public int Changes;
            public void OnTargetChanged(GazeState state) => Changes++;
            public void OnUpdate(GazeState state) { }
        }

        static PointData Thing(int id, float x, float z, int priority = 0) =>
            new PointData(id, new Point(x, 0f, z), 5f, priority);

        static GazeState Look(UpdateGaze gaze, float seconds, params PointData[] points) =>
            gaze.Step(new GazeInput { Points = points }, seconds);

        [Test]
        public void TheHighestPriorityWinsOverTheNearest()
        {
            GazeState state = Look(new UpdateGaze(new Log()), 1f, Thing(1, 0f, 1f), Thing(2, 2f, 2f, priority: 1));
            Assert.That(state.Target.Id, Is.EqualTo(2));
            Assert.That(state.HeadAngle, Is.EqualTo(45f).Within(0.01f));
        }

        [Test]
        public void IgnoresWhatIsTooFarOrBehind()
        {
            GazeState state = Look(new UpdateGaze(new Log()), 1f, Thing(1, 0f, 6f), Thing(2, 0f, -2f));
            Assert.That(state.HasTarget, Is.False);
            Assert.That(state.HeadAngle, Is.EqualTo(0f));
        }

        [Test]
        public void TurnsSmoothlyAndStopsAtTheNeckLimit()
        {
            var gaze = new UpdateGaze(new Log());
            PointData aside = Thing(1, 3f, -0.5f);
            Assert.That(Look(gaze, 0.1f, aside).HeadAngle, Is.EqualTo(18f).Within(0.01f));
            Assert.That(Look(gaze, 2f, aside).HeadAngle, Is.EqualTo(70f).Within(0.01f));
        }

        [Test]
        public void TurnedOffItLooksAhead()
        {
            GazeState state = new UpdateGaze(new Log())
                .Step(new GazeInput { TurnOn = false, Points = new[] { Thing(1, 2f, 2f) } }, 1f);
            Assert.That(state.HasTarget, Is.False);
            Assert.That(state.HeadAngle, Is.EqualTo(0f));
        }

        [Test]
        public void ReportsOnlyTheChangesOfTarget()
        {
            var log = new Log();
            var gaze = new UpdateGaze(log);
            Look(gaze, 0.1f, Thing(1, 0f, 2f));
            Look(gaze, 0.1f, Thing(1, 0f, 2f));
            Look(gaze, 0.1f);
            Assert.That(log.Changes, Is.EqualTo(2));
        }
    }
}

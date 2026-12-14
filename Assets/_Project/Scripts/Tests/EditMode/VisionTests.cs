using Comments.Domain;
using NUnit.Framework;

namespace Comments.Tests
{
    public sealed class VisionTests
    {
        static readonly Position Eyes = new Position(0f, 0f, 0f);
        static Vision Vision() => new Vision(7f, 45f);

        [Test]
        public void SeesWhatIsInFrontAndInRange() =>
            Assert.That(Vision().Evaluate(Eyes, 0f, new Position(0f, 0f, 5f), true), Is.EqualTo(Sight.Seen));

        [TestCase(0f, 8f)]
        [TestCase(5f, 1f)]
        [TestCase(0f, -2f)]
        public void DoesNotSeeOutsideTheCone(float x, float z) =>
            Assert.That(Vision().Evaluate(Eyes, 0f, new Position(x, 0f, z), true), Is.EqualTo(Sight.OutsideCone));

        [Test]
        public void AWallBlocks() =>
            Assert.That(Vision().Evaluate(Eyes, 0f, new Position(0f, 0f, 5f), false), Is.EqualTo(Sight.Blocked));

        [Test]
        public void TheCompanionComesFirst() =>
            Assert.That(TargetRule.Choose(true, true, true), Is.EqualTo(Target.Companion));

        [Test]
        public void AnUntargetableCompanionIsNotThere()
        {
            Assert.That(TargetRule.Choose(true, true, false), Is.EqualTo(Target.Player));
            Assert.That(TargetRule.Choose(false, true, false), Is.EqualTo(Target.None));
        }
    }
}

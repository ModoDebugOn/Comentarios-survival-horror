using Comments.Application;
using NUnit.Framework;

namespace Comments.Tests
{
    public sealed class EscortTests
    {
        sealed class OpenWorld : ILineOfSight
        {
            public bool HasLineOfSight(Point from, Point to) => true;
        }

        sealed class Log : IEscortOutput
        {
            public int Grabbed, Released, Over;
            public ShotData LastShot;
            public void OnCompanionGrabbed(int enemyId) => Grabbed++;
            public void OnCompanionReleased() => Released++;
            public void OnShot(ShotData shot) => LastShot = shot;
            public void OnGameOver() => Over++;
            public void OnUpdate(EscortState state) { }
        }

        static readonly Point Exit = new Point(0f, 0f, -20f);
        static readonly Point Hideout = new Point(3f, 0f, 0f);
        static readonly Point PlayerAt = new Point(0f, 0f, 0f);

        Log log;
        EscortGame game;
        RunEscort run;
        Shoot shoot;
        GiveOrder order;

        [SetUp]
        public void SetUp()
        {
            log = new Log();
            game = new EscortGame(new EscortTuning(), Exit, new[] { new EnemySetup { Id = 1 } }, new[] { Hideout }, log);
            var world = new OpenWorld();
            run = new RunEscort(game, world);
            shoot = new Shoot(game, world);
            order = new GiveOrder(game);
        }

        /// <summary>One step with one enemy, by default looking back towards the player (180 degrees).</summary>
        EscortState Step(Point companion, Point enemy, float enemyFacing = 180f, bool aiming = false, float seconds = 0.1f) =>
            run.Step(new EscortInput
            {
                Player = PlayerAt,
                PlayerFacing = 0f,
                IsAiming = aiming,
                Companion = companion,
                Enemies = new[] { new EnemyPose(1, enemy, enemyFacing) },
            }, seconds);

        static Point At(float x, float z) => new Point(x, 0f, z);

        [Test]
        public void FollowingSheGoesBehindThePlayer()
        {
            EscortState state = Step(At(2f, 2f), At(0f, 30f));
            Assert.That(state.CompanionDestination.Z, Is.EqualTo(-1.3f).Within(0.001f));
        }

        [Test]
        public void WaitingSheStaysWhereSheIs()
        {
            order.ToggleFollowWait();
            EscortState state = Step(At(2f, 2f), At(0f, 30f));
            Assert.That(state.Mood, Is.EqualTo(CompanionMood.Waiting));
            Assert.That(state.CompanionDestination.X, Is.EqualTo(2f));
        }

        [Test]
        public void AnEnemyThatReachesHerCarriesHerToTheExit()
        {
            EscortState state = Step(At(0f, 4f), At(0f, 4.8f));
            Assert.That(state.Mood, Is.EqualTo(CompanionMood.Carried));
            Assert.That(state.Enemies[0].Activity, Is.EqualTo(EnemyActivity.Carrying));
            Assert.That(state.Enemies[0].Destination.Z, Is.EqualTo(Exit.Z));
            Assert.That(log.Grabbed, Is.EqualTo(1));
        }

        [Test]
        public void CrossingTheExitWithHerEndsTheGameOnce()
        {
            Step(At(0f, 4f), At(0f, 4.8f));
            Step(At(0f, 4f), Exit);
            EscortState state = Step(At(0f, 4f), Exit);
            Assert.That(state.IsOver, Is.True);
            Assert.That(log.Over, Is.EqualTo(1));
        }

        [Test]
        public void ShootingTheCarrierReleasesHer()
        {
            Step(At(0f, 4f), At(0f, 4.8f));
            shoot.Fire(PlayerAt, 0f);
            EscortState state = Step(At(0f, 4.8f), At(0f, 4.8f));
            Assert.That(log.Released, Is.EqualTo(1));
            Assert.That(state.Mood, Is.EqualTo(CompanionMood.Following));
            Assert.That(state.Enemies[0].Activity, Is.EqualTo(EnemyActivity.Stunned));
        }

        [Test]
        public void AStunnedEnemyRecovers()
        {
            Step(At(9f, 9f), At(0f, 6f), 0f);
            shoot.Fire(PlayerAt, 0f);
            EscortState state = Step(At(9f, 9f), At(0f, 6f), 0f, seconds: 3.1f);
            Assert.That(state.Enemies[0].Activity, Is.Not.EqualTo(EnemyActivity.Stunned));
        }

        [Test]
        public void AShotAsideMisses()
        {
            Step(At(9f, 9f), At(3f, 6f));
            shoot.Fire(PlayerAt, 0f);
            Assert.That(log.LastShot.Hit, Is.False);
        }

        [Test]
        public void InvisibleSheIsSeenButNotTargeted()
        {
            game.ToggleInvisible();
            EscortState state = Step(At(0f, 4f), At(0f, 4.8f));
            Assert.That(state.Enemies[0].CompanionSight, Is.EqualTo(SightVerdict.Seen));
            Assert.That(state.Mood, Is.EqualTo(CompanionMood.Following));
            Assert.That(log.Grabbed, Is.EqualTo(0));
        }

        [Test]
        public void SheOnlyHidesNextToAHideout()
        {
            Assert.That(order.ToggleHide(At(20f, 0f)), Is.False);
            Assert.That(order.ToggleHide(PlayerAt), Is.False, "3 m away is out of reach");
            Assert.That(order.ToggleHide(At(2f, 0f)), Is.True);
        }

        [Test]
        public void HiddenSheCannotBeTaken()
        {
            order.ToggleHide(At(2f, 0f));
            Step(Hideout, At(0f, 30f));
            EscortState state = Step(Hideout, At(3f, 0.8f));
            Assert.That(state.Mood, Is.EqualTo(CompanionMood.Hidden));
            Assert.That(log.Grabbed, Is.EqualTo(0));
        }

        [Test]
        public void SheDucksWhenTheAimCrossesHer()
        {
            Assert.That(Step(At(0f, 3f), At(9f, 30f), aiming: true).IsCrouched, Is.True);
            Assert.That(Step(At(2f, 3f), At(9f, 30f), aiming: true).IsCrouched, Is.False);
            Assert.That(Step(At(0f, 3f), At(9f, 30f)).IsCrouched, Is.False);
        }

        [Test]
        public void RestartPutsEverythingBack()
        {
            Step(At(0f, 4f), At(0f, 4.8f));
            Step(At(0f, 4f), Exit);
            game.Restart(At(0f, -1f));
            EscortState state = Step(At(0f, -1f), At(0f, 30f));
            Assert.That(state.IsOver, Is.False);
            Assert.That(state.Mood, Is.EqualTo(CompanionMood.Following));
        }
    }
}

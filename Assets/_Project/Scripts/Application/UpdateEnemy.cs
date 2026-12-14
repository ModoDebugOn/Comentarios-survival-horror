using Comments.Domain;

namespace Comments.Application
{
    /// <summary>Use case: what one enemy sees and does this step.</summary>
    public sealed class UpdateEnemy
    {
        readonly EscortGame game;
        readonly ILineOfSight world;

        public UpdateEnemy(EscortGame game, ILineOfSight world)
        {
            this.game = game;
            this.world = world;
        }

        public EnemyData Step(int enemyId, Point position, float facing, Point player, float seconds)
        {
            Enemy enemy = game.Enemies.Find(e => e.Id == enemyId);
            Companion her = game.Companion;
            EscortTuning tuning = game.Tuning;

            Position at = position.ToDomain();
            Position playerAt = player.ToDomain();
            game.EnemyPositions[enemyId] = at;
            enemy.Tick(seconds);

            var vision = new Vision(tuning.VisionRange, tuning.VisionHalfAngle);
            Sight playerSight = vision.Evaluate(at, facing, playerAt, world.HasLineOfSight(position, player));
            Sight herSight = her.State == CompanionState.Hidden
                ? Sight.Blocked
                : vision.Evaluate(at, facing, her.Position, world.HasLineOfSight(position, her.Position.ToData()));

            Position destination = at;
            if (enemy.State == EnemyState.Carrying)
            {
                her.Position = at;
                destination = game.Exit;
                if (at.FlatDistanceTo(game.Exit) <= tuning.ExitRadius) game.End();
            }
            else if (enemy.State != EnemyState.Stunned)
            {
                destination = ChaseOrPatrol(enemy, at, playerAt, playerSight == Sight.Seen, herSight == Sight.Seen);
            }

            return new EnemyData(enemyId, (EnemyActivity)(int)enemy.State, destination.ToData(),
                                 (SightVerdict)(int)playerSight, (SightVerdict)(int)herSight);
        }

        Position ChaseOrPatrol(Enemy enemy, Position at, Position playerAt, bool seesPlayer, bool seesHer)
        {
            Companion her = game.Companion;
            bool canTarget = !game.IsInvisible
                             && her.State != CompanionState.Hidden && her.State != CompanionState.Carried;

            Target target = TargetRule.Choose(seesPlayer, seesHer, canTarget);
            if (target != Target.None)
                enemy.Chase(target, target == Target.Companion ? her.Position : playerAt);

            // Already after her, reaching her is enough, seen or not at that very instant.
            if (canTarget && enemy.Target == Target.Companion && at.FlatDistanceTo(her.Position) <= game.Tuning.GrabDistance)
            {
                enemy.Carry();
                her.PickUp();
                game.Output.OnCompanionGrabbed(enemy.Id);
                return game.Exit;
            }

            if (enemy.State == EnemyState.Chasing)
            {
                bool nothingThere = target == Target.None && at.FlatDistanceTo(enemy.LastSeen) <= game.Tuning.ArriveDistance;
                bool gone = enemy.Target == Target.Companion && !canTarget;
                if (!nothingThere && !gone) return enemy.LastSeen;
                enemy.LoseTrack();
            }
            return enemy.PatrolPoint(at, game.Tuning.ArriveDistance);
        }
    }
}

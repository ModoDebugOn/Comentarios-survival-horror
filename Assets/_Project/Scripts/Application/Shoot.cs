using Comments.Domain;

namespace Comments.Application
{
    /// <summary>Use case: a shot. It stuns the first enemy in the line and makes it drop her.</summary>
    public sealed class Shoot
    {
        readonly EscortGame game;
        readonly ILineOfSight world;

        public Shoot(EscortGame game, ILineOfSight world)
        {
            this.game = game;
            this.world = world;
        }

        public void Fire(Point player, float facing)
        {
            if (game.IsOver) return;

            Position origin = player.ToDomain();
            Enemy victim = null;
            float nearest = game.Tuning.ShotRange;
            foreach (Enemy enemy in game.Enemies)
            {
                if (!game.EnemyPositions.TryGetValue(enemy.Id, out Position at)) continue;
                if (!LineOfFire.Crosses(origin, facing, nearest, at, game.Tuning.BodyRadius, out float along)) continue;
                if (!world.HasLineOfSight(player, at.ToData())) continue;
                victim = enemy;
                nearest = along;
            }

            Position end = victim != null ? game.EnemyPositions[victim.Id] : origin.Moved(facing, game.Tuning.ShotRange);
            game.Output.OnShot(new ShotData(victim != null, victim?.Id ?? 0, end.ToData()));
            if (victim == null) return;

            bool wasCarrying = victim.State == EnemyState.Carrying;
            victim.Stun(game.Tuning.StunSeconds);
            if (!wasCarrying) return;

            game.Companion.Release();
            game.Output.OnCompanionReleased();
        }
    }
}

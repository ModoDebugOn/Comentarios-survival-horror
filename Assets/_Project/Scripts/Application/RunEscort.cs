using System.Collections.Generic;

namespace Comments.Application
{
    public readonly struct EnemyPose
    {
        public int Id { get; }
        public Point Position { get; }
        public float Facing { get; }

        public EnemyPose(int id, Point position, float facing)
        {
            Id = id;
            Position = position;
            Facing = facing;
        }
    }

    /// <summary>What Unity knows at one step.</summary>
    public sealed class EscortInput
    {
        public Point Player;
        public float PlayerFacing;
        public bool IsAiming;
        public Point Companion;
        public IReadOnlyList<EnemyPose> Enemies;
    }

    /// <summary>Use case: one step of the whole escort, and the state to move and draw it.</summary>
    public sealed class RunEscort
    {
        readonly EscortGame game;
        readonly UpdateCompanion companion;
        readonly UpdateEnemy enemies;

        public RunEscort(EscortGame game, ILineOfSight world)
        {
            this.game = game;
            companion = new UpdateCompanion(game);
            enemies = new UpdateEnemy(game, world);
        }

        public EscortState Step(EscortInput input, float seconds)
        {
            var (destination, followPoint) =
                companion.Step(input.Companion, input.Player, input.PlayerFacing, input.IsAiming);

            var data = new List<EnemyData>(input.Enemies.Count);
            foreach (EnemyPose pose in input.Enemies)
                data.Add(enemies.Step(pose.Id, pose.Position, pose.Facing, input.Player, game.IsOver ? 0f : seconds));

            var state = new EscortState((CompanionMood)(int)game.Companion.State, game.Companion.IsCrouched,
                destination, followPoint, game.IsInvisible, game.IsOver,
                game.Tuning.VisionRange, game.Tuning.VisionHalfAngle, data);
            game.Output.OnUpdate(state);
            return state;
        }
    }
}

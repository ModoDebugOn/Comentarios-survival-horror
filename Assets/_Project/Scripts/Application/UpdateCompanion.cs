using Comments.Domain;

namespace Comments.Application
{
    /// <summary>Use case: where she goes this step, and whether she ducks.</summary>
    public sealed class UpdateCompanion
    {
        readonly EscortGame game;

        public UpdateCompanion(EscortGame game) => this.game = game;

        /// <returns>Where Unity has to walk her to, and her place behind the player.</returns>
        public (Point destination, Point followPoint) Step(Point companion, Point player, float playerFacing, bool isAiming)
        {
            Companion her = game.Companion;
            Position at = companion.ToDomain();
            Position playerAt = player.ToDomain();
            Position followPoint = playerAt.Moved(playerFacing + 180f, game.Tuning.FollowDistance)
                .Moved(playerFacing - 90f, game.Tuning.FollowSide);

            // Carried, she is wherever her carrier is: UpdateEnemy says so.
            if (her.State != CompanionState.Carried) her.Position = at;

            if (her.State == CompanionState.GoingToHide && at.FlatDistanceTo(her.Hideout) <= game.Tuning.ArriveDistance)
                her.ArriveAtHideout();

            her.IsCrouched = isAiming
                && her.State != CompanionState.Carried && her.State != CompanionState.Hidden
                && LineOfFire.Crosses(playerAt, playerFacing, game.Tuning.ShotRange, her.Position, game.Tuning.BodyRadius, out _);

            Position destination = her.Position;
            if (her.State == CompanionState.Following) destination = followPoint;
            else if (her.State == CompanionState.GoingToHide) destination = her.Hideout;

            return (destination.ToData(), followPoint.ToData());
        }
    }
}

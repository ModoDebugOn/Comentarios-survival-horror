using Comments.Domain;

namespace Comments.Application
{
    /// <summary>Use case: the orders the player gives her.</summary>
    public sealed class GiveOrder
    {
        readonly EscortGame game;

        public GiveOrder(EscortGame game) => this.game = game;

        /// <summary>Follow or wait. Said to her while hidden, she comes out.</summary>
        public void ToggleFollowWait()
        {
            if (game.IsOver) return;
            if (game.Companion.State == CompanionState.Following) game.Companion.Wait();
            else game.Companion.Follow();
        }

        /// <summary>Hide in the hideout the player is standing next to; false if there is none.</summary>
        public bool ToggleHide(Point player)
        {
            if (game.IsOver) return false;
            if (game.Companion.State == CompanionState.Hidden)
            {
                game.Companion.Follow();
                return true;
            }

            Position from = player.ToDomain();
            foreach (Position hideout in game.Hideouts)
            {
                if (from.FlatDistanceTo(hideout) > game.Tuning.HideoutReach) continue;
                game.Companion.HideIn(hideout);
                return true;
            }
            return false;
        }
    }
}

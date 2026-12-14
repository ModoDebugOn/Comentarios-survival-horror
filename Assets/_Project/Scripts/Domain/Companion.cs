namespace Comments.Domain
{
    public enum CompanionState
    {
        Following,
        Waiting,
        GoingToHide,
        Hidden,
        Carried,
    }

    /// <summary>The person you escort: what she is doing and the changes she accepts.</summary>
    public sealed class Companion
    {
        public CompanionState State { get; private set; } = CompanionState.Following;

        public Position Position { get; set; }

        /// <summary>Ducking because the player's aim crosses her.</summary>
        public bool IsCrouched { get; set; }

        /// <summary>Where she is going to hide, or where she is hidden.</summary>
        public Position Hideout { get; private set; }

        /// <summary>Carried, she takes no orders.</summary>
        public void Follow()
        {
            if (State != CompanionState.Carried) State = CompanionState.Following;
        }

        public void Wait()
        {
            if (State == CompanionState.Following) State = CompanionState.Waiting;
        }

        public void HideIn(Position hideout)
        {
            if (State == CompanionState.Carried || State == CompanionState.Hidden) return;
            Hideout = hideout;
            State = CompanionState.GoingToHide;
        }

        public void ArriveAtHideout()
        {
            if (State == CompanionState.GoingToHide) State = CompanionState.Hidden;
        }

        public void PickUp()
        {
            if (State == CompanionState.Hidden) return;
            State = CompanionState.Carried;
            IsCrouched = false;
        }

        public void Release()
        {
            if (State == CompanionState.Carried) State = CompanionState.Following;
        }

        public void Reset(Position position)
        {
            State = CompanionState.Following;
            Position = position;
            IsCrouched = false;
        }
    }
}

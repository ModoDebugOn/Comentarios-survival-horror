namespace Comments.Application
{
    /// <summary>Where the escort reports what happens. Infrastructure implements it.</summary>
    public interface IEscortOutput
    {
        void OnCompanionGrabbed(int enemyId);
        void OnCompanionReleased();
        void OnShot(ShotData shot);
        void OnGameOver();
        void OnUpdate(EscortState state);
    }
}

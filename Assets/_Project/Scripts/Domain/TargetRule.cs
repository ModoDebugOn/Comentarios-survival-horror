namespace Comments.Domain
{
    public enum Target
    {
        None,
        Player,
        Companion,
    }

    /// <summary>
    /// Who an enemy goes after. Seeing both, the companion: that is what makes it an escort.
    /// If she cannot be targeted (hidden, already carried or "invisible"), it is as if she were not there.
    /// </summary>
    public static class TargetRule
    {
        public static Target Choose(bool seesPlayer, bool seesCompanion, bool companionCanBeTargeted)
        {
            if (seesCompanion && companionCanBeTargeted) return Target.Companion;
            return seesPlayer ? Target.Player : Target.None;
        }
    }
}

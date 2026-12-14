using System;
using System.Collections.Generic;
using Comments.Domain;

namespace Comments.Application
{
    /// <summary>Where one enemy starts and the round it walks.</summary>
    public sealed class EnemySetup
    {
        public int Id;
        public IReadOnlyList<Point> Route;
    }

    /// <summary>
    /// The game in progress: the companion, the enemies, the exit and the hideouts. The use cases
    /// (GiveOrder, UpdateCompanion, UpdateEnemy, Shoot) work on it; it also handles restart,
    /// the invisible mode and the end of the game.
    /// </summary>
    public sealed class EscortGame
    {
        internal readonly Companion Companion = new Companion();
        internal readonly List<Enemy> Enemies = new List<Enemy>();
        internal readonly List<Position> Hideouts = new List<Position>();

        /// <summary>Where each enemy was in the last step, as Unity told us.</summary>
        internal readonly Dictionary<int, Position> EnemyPositions = new Dictionary<int, Position>();

        internal readonly Position Exit;
        internal readonly IEscortOutput Output;

        public EscortTuning Tuning { get; }
        public bool IsInvisible { get; private set; }
        public bool IsOver { get; private set; }

        public EscortGame(EscortTuning tuning, Point exit, IEnumerable<EnemySetup> enemies,
                          IEnumerable<Point> hideouts, IEscortOutput output)
        {
            Tuning = tuning ?? throw new ArgumentNullException(nameof(tuning));
            Output = output ?? throw new ArgumentNullException(nameof(output));
            Exit = exit.ToDomain();

            foreach (EnemySetup setup in enemies)
            {
                var route = new List<Position>();
                if (setup.Route != null)
                    foreach (Point p in setup.Route) route.Add(p.ToDomain());
                Enemies.Add(new Enemy(setup.Id, route));
            }
            foreach (Point p in hideouts) Hideouts.Add(p.ToDomain());
        }

        public void ToggleInvisible()
        {
            IsInvisible = !IsInvisible;
            if (!IsInvisible) return;

            // Whoever was after her forgets her on the spot (but the one carrying her keeps her).
            foreach (Enemy enemy in Enemies)
                if (enemy.Target == Target.Companion) enemy.LoseTrack();
        }

        public void Restart(Point companionStart)
        {
            Companion.Reset(companionStart.ToDomain());
            foreach (Enemy enemy in Enemies) enemy.Reset();
            EnemyPositions.Clear();
            IsOver = false;
        }

        internal void End()
        {
            if (IsOver) return;
            IsOver = true;
            Output.OnGameOver();
        }
    }
}

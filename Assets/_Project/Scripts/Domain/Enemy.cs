using System.Collections.Generic;

namespace Comments.Domain
{
    public enum EnemyState
    {
        Patrolling,
        Chasing,
        Carrying,
        Stunned,
    }

    /// <summary>One enemy: its patrol, what it remembers of the last thing it saw and whether it has her.</summary>
    public sealed class Enemy
    {
        readonly IReadOnlyList<Position> route;
        int waypoint;
        float stunLeft;

        public int Id { get; }
        public EnemyState State { get; private set; } = EnemyState.Patrolling;
        public Target Target { get; private set; }

        /// <summary>Where it saw its target for the last time.</summary>
        public Position LastSeen { get; private set; }

        public Enemy(int id, IReadOnlyList<Position> route)
        {
            Id = id;
            this.route = route;
        }

        public void Chase(Target target, Position seenAt)
        {
            if (State == EnemyState.Carrying || State == EnemyState.Stunned || target == Target.None) return;
            State = EnemyState.Chasing;
            Target = target;
            LastSeen = seenAt;
        }

        /// <summary>Gives up the chase: back to the patrol.</summary>
        public void LoseTrack()
        {
            if (State != EnemyState.Chasing) return;
            State = EnemyState.Patrolling;
            Target = Target.None;
        }

        public void Carry()
        {
            State = EnemyState.Carrying;
            Target = Target.None;
        }

        public void Stun(float seconds)
        {
            State = EnemyState.Stunned;
            Target = Target.None;
            stunLeft = seconds;
        }

        public void Tick(float seconds)
        {
            if (State != EnemyState.Stunned) return;
            stunLeft -= seconds;
            if (stunLeft <= 0f) State = EnemyState.Patrolling;
        }

        /// <summary>The patrol point it is walking to (its own position if it has no route).</summary>
        public Position PatrolPoint(Position position, float arriveDistance)
        {
            if (route.Count == 0) return position;
            if (position.FlatDistanceTo(route[waypoint]) <= arriveDistance) waypoint = (waypoint + 1) % route.Count;
            return route[waypoint];
        }

        public void Reset()
        {
            State = EnemyState.Patrolling;
            Target = Target.None;
            waypoint = 0;
            stunLeft = 0f;
        }
    }
}

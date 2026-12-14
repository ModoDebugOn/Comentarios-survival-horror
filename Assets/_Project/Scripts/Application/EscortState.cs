using System.Collections.Generic;

namespace Comments.Application
{
    public enum CompanionMood
    {
        Following,
        Waiting,
        GoingToHide,
        Hidden,
        Carried,
    }

    public enum EnemyActivity
    {
        Patrolling,
        Chasing,
        Carrying,
        Stunned,
    }

    public enum SightVerdict
    {
        OutsideCone,
        Blocked,
        Seen,
    }

    /// <summary>One enemy, to move it and to draw it.</summary>
    public readonly struct EnemyData
    {
        public int Id { get; }
        public EnemyActivity Activity { get; }

        /// <summary>Where Unity has to walk it to (its own position = stand still).</summary>
        public Point Destination { get; }

        public SightVerdict PlayerSight { get; }

        /// <summary>What its eyes get of her, even when it ignores her: the debug ray shows both things.</summary>
        public SightVerdict CompanionSight { get; }

        public EnemyData(int id, EnemyActivity activity, Point destination, SightVerdict playerSight, SightVerdict companionSight)
        {
            Id = id;
            Activity = activity;
            Destination = destination;
            PlayerSight = playerSight;
            CompanionSight = companionSight;
        }
    }

    /// <summary>The escort at one instant.</summary>
    public sealed class EscortState
    {
        public CompanionMood Mood { get; }
        public bool IsCrouched { get; }
        public Point CompanionDestination { get; }

        /// <summary>Her place behind the player, for the debug layer.</summary>
        public Point FollowPoint { get; }

        /// <summary>The enemies do not target her.</summary>
        public bool IsInvisible { get; }

        public bool IsOver { get; }
        public float VisionRange { get; }
        public float VisionHalfAngle { get; }
        public IReadOnlyList<EnemyData> Enemies { get; }

        public EscortState(CompanionMood mood, bool isCrouched, Point companionDestination, Point followPoint,
                           bool isInvisible, bool isOver, float visionRange, float visionHalfAngle,
                           IReadOnlyList<EnemyData> enemies)
        {
            Mood = mood;
            IsCrouched = isCrouched;
            CompanionDestination = companionDestination;
            FollowPoint = followPoint;
            IsInvisible = isInvisible;
            IsOver = isOver;
            VisionRange = visionRange;
            VisionHalfAngle = visionHalfAngle;
            Enemies = enemies;
        }
    }

    public readonly struct ShotData
    {
        public bool Hit { get; }

        /// <summary>The enemy that was hit (only if <see cref="Hit"/>).</summary>
        public int EnemyId { get; }

        /// <summary>Where the bullet ends.</summary>
        public Point End { get; }

        public ShotData(bool hit, int enemyId, Point end)
        {
            Hit = hit;
            EnemyId = enemyId;
            End = end;
        }
    }
}

using System;
using System.Collections.Generic;
using Comments.Application;
using Comments.Presentation;
using UnityEngine;

namespace Comments.Infrastructure
{
    /// <summary>Takes what the logic reports to the views.</summary>
    public sealed class EscortPresenter : MonoBehaviour, IEscortOutput
    {
        public CompanionView Companion;
        public GunView Gun;
        public EndScreenView EndScreen;
        public EscortLayersView Debugging;

        /// <summary>One per enemy, in the order of their ids.</summary>
        public List<EnemyView> Enemies = new List<EnemyView>();

        public event Action CompanionReleased;

        public void OnCompanionGrabbed(int enemyId) { }

        public void OnCompanionReleased() => CompanionReleased?.Invoke();

        public void OnShot(ShotData shot) => Gun.Fire(new Vector3(shot.End.X, PhysicsLineOfSight.EyeHeight, shot.End.Z));

        public void OnGameOver() => EndScreen.SetShown(true);

        public void OnUpdate(EscortState state)
        {
            Companion.Show(state.IsCrouched, state.Mood == CompanionMood.Carried, state.Mood == CompanionMood.Hidden);
            foreach (EnemyData enemy in state.Enemies)
            {
                Enemies[enemy.Id].Show(enemy.Activity == EnemyActivity.Stunned);
                Debugging.SetEnemy(enemy.Id, Mark(state, enemy));
            }
            Debugging.SetVision(state.VisionRange, state.VisionHalfAngle);
            Debugging.SetCompanion(new Vector3(state.FollowPoint.X, state.FollowPoint.Y, state.FollowPoint.Z),
                state.Mood == CompanionMood.Following, state.IsInvisible);
        }

        static SightMark Mark(EscortState state, EnemyData enemy)
        {
            if (enemy.Activity == EnemyActivity.Stunned) return SightMark.Stunned;
            // Carried or inside the chest there is nothing to look at.
            if (state.Mood == CompanionMood.Carried || state.Mood == CompanionMood.Hidden) return SightMark.Nothing;
            if (enemy.CompanionSight == SightVerdict.OutsideCone) return SightMark.Nothing;
            if (enemy.CompanionSight == SightVerdict.Blocked) return SightMark.Blocked;
            return state.IsInvisible ? SightMark.Ignored : SightMark.Detected;
        }
    }
}

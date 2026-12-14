namespace Comments.Application
{
    /// <summary>The numbers of the escort, adjustable from Unity. Our own values.</summary>
    [System.Serializable]
    public sealed class EscortTuning
    {
        public float VisionRange = 7f;
        public float VisionHalfAngle = 45f;
        public float FollowDistance = 1.3f;
        /// <summary>To the left of the straight line behind him, so she does not cover him from the camera.</summary>
        public float FollowSide = 1.3f;
        public float GrabDistance = 1.2f;
        public float ArriveDistance = 0.3f;
        public float ExitRadius = 1f;
        public float HideoutReach = 2f;
        public float ShotRange = 12f;
        public float BodyRadius = 0.5f;
        public float StunSeconds = 3f;
    }
}

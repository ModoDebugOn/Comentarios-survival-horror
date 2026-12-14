using UnityEngine;

namespace Comments.Infrastructure
{
    /// <summary>The escort: walks with the keys and looks where he walks, or at the pointer when aiming.</summary>
    [RequireComponent(typeof(WalkerMover))]
    public sealed class PlayerMover : MonoBehaviour
    {
        public float Speed = 4f;
        public float AimSpeed = 2f;
        public float TurnSpeed = 540f;

        CharacterController body;

        public void Move(Vector2 input, Vector3? aimAt, float seconds)
        {
            if (body == null) body = GetComponent<CharacterController>();

            var direction = new Vector3(input.x, 0f, input.y);
            body.Move(direction * ((aimAt.HasValue ? AimSpeed : Speed) * seconds));
            Vector3 p = transform.position;
            transform.position = new Vector3(p.x, 0f, p.z);

            Vector3 look = aimAt.HasValue ? aimAt.Value - transform.position : direction;
            look.y = 0f;
            if (look.sqrMagnitude < 0.01f) return;
            transform.rotation = Quaternion.RotateTowards(transform.rotation,
                Quaternion.LookRotation(look), TurnSpeed * seconds);
        }
    }
}

using UnityEngine;
using UnityEngine.InputSystem;

namespace Comments.Infrastructure
{
    /// <summary>Keyboard and mouse of the two scenes, or whoever replaces them (see DemoInput).</summary>
    public sealed class EscortInputReader : MonoBehaviour
    {
        public Vector2 Move
        {
            get
            {
                if (DemoInput.Scripted != null) return DemoInput.Scripted.Move;
                Keyboard k = Keyboard.current;
                if (k == null) return Vector2.zero;
                var move = new Vector2((k.dKey.isPressed ? 1f : 0f) - (k.aKey.isPressed ? 1f : 0f),
                                       (k.wKey.isPressed ? 1f : 0f) - (k.sKey.isPressed ? 1f : 0f));
                return Vector2.ClampMagnitude(move, 1f);
            }
        }

        public bool AimHeld => DemoInput.Scripted != null ? DemoInput.Scripted.AimHeld : Mouse.current != null && Mouse.current.rightButton.isPressed;
        public bool FirePressed => DemoInput.Scripted != null ? DemoInput.Scripted.Pressed("Fire") : Mouse.current != null && Mouse.current.leftButton.wasPressedThisFrame;
        public Vector2 Pointer => Mouse.current != null ? Mouse.current.position.ReadValue() : Vector2.zero;

        public Vector2 LookDelta => DemoInput.Scripted == null && Mouse.current != null ? Mouse.current.delta.ReadValue() : Vector2.zero;
        public bool OverheadPressed => Keyboard.current != null && Keyboard.current.cKey.wasPressedThisFrame;
        public bool ReleasePressed => Keyboard.current != null && Keyboard.current.escapeKey.wasPressedThisFrame;
        public bool ClickPressed => Mouse.current != null && Mouse.current.leftButton.wasPressedThisFrame;

        public bool ExaminePressed => Keyboard.current != null && Keyboard.current.spaceKey.wasPressedThisFrame;

        public bool AllLayersPressed => Keyboard.current != null && Keyboard.current.tabKey.wasPressedThisFrame;

        /// <summary>The debug layer whose number was pressed (0 to 3), or -1.</summary>
        public int LayerPressed
        {
            get
            {
                Keyboard k = Keyboard.current;
                if (k == null) return -1;
                if (k.digit1Key.wasPressedThisFrame) return 0;
                if (k.digit2Key.wasPressedThisFrame) return 1;
                if (k.digit3Key.wasPressedThisFrame) return 2;
                return k.digit4Key.wasPressedThisFrame ? 3 : -1;
            }
        }

        public bool OrderPressed => DemoInput.Scripted != null ? DemoInput.Scripted.Pressed("Order") : Keyboard.current != null && Keyboard.current.eKey.wasPressedThisFrame;
        public bool HidePressed => DemoInput.Scripted != null ? DemoInput.Scripted.Pressed("Hide") : Keyboard.current != null && Keyboard.current.fKey.wasPressedThisFrame;
        public bool InvisiblePressed => Keyboard.current != null && Keyboard.current.vKey.wasPressedThisFrame;
        public bool RestartPressed => Keyboard.current != null && Keyboard.current.rKey.wasPressedThisFrame;
    }
}

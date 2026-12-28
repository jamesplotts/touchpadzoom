using System;
using UI;
using UnityEngine;
using UnityEngine.InputSystem;

namespace TouchpadZoom
{
    internal sealed class ZoomInput : MonoBehaviour
    {
        // Full screen height of vertical cursor movement equals 25 scroll notches at 1.0x speed.
        private const float NotchesPerScreenHeight = 25f;
        private const float RawAxisScale = 0.6f;
        private const float MaxNotchesPerFrame = 10f;

        private static int _sampledFrame = -1;
        private static bool _wasHeld;
        private static float _lastMouseY;
        private static float _frameDelta;
        private static bool _hasMapAnchor;
        private static Vector2 _mapAnchor;

        internal static bool IsActive
        {
            get
            {
                Sample();
                return _wasHeld;
            }
        }

        internal static float Delta
        {
            get
            {
                Sample();
                return _frameDelta;
            }
        }

        internal static Vector2 GetMapAnchor(Func<Vector2> currentNormalized)
        {
            Sample();
            if (!_hasMapAnchor)
            {
                _mapAnchor = currentNormalized();
                _hasMapAnchor = true;
            }
            return _mapAnchor;
        }

        internal static void Reset()
        {
            _sampledFrame = -1;
            _wasHeld = false;
            _lastMouseY = 0f;
            _frameDelta = 0f;
            _hasMapAnchor = false;
            _mapAnchor = Vector2.zero;
        }

        private void Update()
        {
            Sample();
        }

        private static void Sample()
        {
            int frame = Time.frameCount;
            if (_sampledFrame == frame)
            {
                return;
            }
            _sampledFrame = frame;

            bool held = Settings.Current.Enabled && GameInput.MovementInputEnabled && IsCtrlShiftHeld();
            if (!held)
            {
                _wasHeld = false;
                _hasMapAnchor = false;
                _frameDelta = 0f;
                return;
            }

            float mouseY = Input.mousePosition.y;
            if (!_wasHeld)
            {
                _wasHeld = true;
                _hasMapAnchor = false;
                _lastMouseY = mouseY;
                _frameDelta = 0f;
                return;
            }

            float notches = 0f;
            if (Cursor.lockState == CursorLockMode.Locked)
            {
                notches = Input.GetAxisRaw("Mouse Y") * RawAxisScale;
            }
            else
            {
                float pixelDy = mouseY - _lastMouseY;
                _lastMouseY = mouseY;
                if (Mathf.Abs(pixelDy) > 0.001f)
                {
                    float denom = Mathf.Max(200f, Screen.height);
                    notches = (pixelDy / denom) * NotchesPerScreenHeight;
                }
                else if (mouseY <= 1f || mouseY >= Screen.height - 1f)
                {
                    // Cursor is pinned at the top/bottom edge; fall back to raw mouse axis if available.
                    notches = Input.GetAxisRaw("Mouse Y") * RawAxisScale;
                }
            }

            notches *= Mathf.Clamp(Settings.Current.Speed, 0.2f, 3.0f);
            if (Settings.Current.Invert)
            {
                notches = -notches;
            }
            _frameDelta = Mathf.Clamp(notches, -MaxNotchesPerFrame, MaxNotchesPerFrame);
        }

        private static bool IsCtrlShiftHeld()
        {
            bool ctrl = GameInput.IsControlDown
                || Input.GetKey(KeyCode.LeftControl)
                || Input.GetKey(KeyCode.RightControl);
            if (!ctrl)
            {
                return false;
            }

            bool shift = GameInput.IsShiftDown
                || Input.GetKey(KeyCode.LeftShift)
                || Input.GetKey(KeyCode.RightShift);
            if (!shift)
            {
                return false;
            }

            // Exclude Alt so streaming shortcuts like Moonlight's Ctrl+Alt+Shift don't trigger zoom.
            Keyboard kb = Keyboard.current;
            bool alt = Input.GetKey(KeyCode.LeftAlt)
                || Input.GetKey(KeyCode.RightAlt)
                || (kb != null && (kb.leftAltKey.isPressed || kb.rightAltKey.isPressed));
            return !alt;
        }
    }
}

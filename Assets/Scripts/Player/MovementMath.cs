// Pure movement math (no scene objects), tested in Assets/Tests/EditMode.
using UnityEngine;

namespace DuneGlider.Player
{
    public static class MovementMath
    {
        // Stick input (x = right, y = forward) turned into a flat world direction, length at most 1.
        public static Vector3 CameraRelative(Vector2 input, float cameraYawDegrees)
        {
            Vector2 clamped = Vector2.ClampMagnitude(input, 1f);
            return Quaternion.Euler(0f, cameraYawDegrees, 0f) * new Vector3(clamped.x, 0f, clamped.y);
        }

        // Upward speed needed to reach jumpHeight metres.
        public static float JumpVelocity(float jumpHeight, float gravity)
        {
            return Mathf.Sqrt(2f * jumpHeight * Mathf.Abs(gravity));
        }
    }
}

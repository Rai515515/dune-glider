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

        // T74: a light push walks, a full push jogs, sprint runs.
        public static float FootSpeed(float push, bool sprint, float walk, float jog, float run)
        {
            if (push < 0.01f) return 0f;
            if (sprint) return run;
            return push < 0.55f ? walk * push / 0.55f : Mathf.Lerp(walk, jog, (push - 0.55f) / 0.4f);
        }

        // Upward speed needed to reach jumpHeight metres.
        public static float JumpVelocity(float jumpHeight, float gravity)
        {
            return Mathf.Sqrt(2f * jumpHeight * Mathf.Abs(gravity));
        }

        // Smoothly approaches a target flat velocity without overshooting (T47).
        public static Vector3 Approach(Vector3 current, Vector3 target, float maxDelta)
        {
            if (maxDelta <= 0f) return current;
            Vector3 delta = target - current;
            float distance = delta.magnitude;
            if (distance <= maxDelta || distance < 0.0001f) return target;
            return current + delta / distance * maxDelta;
        }
    }
}

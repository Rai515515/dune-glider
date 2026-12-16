// Pure sliding math. Positive slope means downhill.
using UnityEngine;

namespace DuneGlider.Player
{
    public static class SlideMath
    {
        public static float StepSpeed(float speed, float slopeDegrees, float dt, float friction, float maxSpeed)
        {
            float rad = slopeDegrees * Mathf.Deg2Rad;
            float accel = 9.81f * Mathf.Sin(rad) - friction * 9.81f * Mathf.Cos(rad);
            return Mathf.Clamp(speed + accel * dt, 0f, maxSpeed);
        }

        public static bool CanStartSlide(float slopeDegrees, float currentSpeed)
        {
            return slopeDegrees >= 8f || currentSpeed >= 5f;
        }

        public static bool ShouldStopSlide(float speed)
        {
            return speed < 1.5f;
        }
    }
}

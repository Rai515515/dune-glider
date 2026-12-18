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

        // Signed lean angle (degrees): 0 at rest, full maxLeanDeg at full steer and 20 m/s or more.
        public static float Lean(float steerInput, float speed, float maxLeanDeg)
        {
            float speed01 = Mathf.Clamp01(speed / 20f);
            return Mathf.Clamp(steerInput, -1f, 1f) * speed01 * maxLeanDeg;
        }

        // Steering at speed bleeds a little speed (carveDrag = fraction per second at full steer).
        public static float Carve(float speed, float steerInput, float carveDrag, float dt)
        {
            float loss = Mathf.Abs(Mathf.Clamp(steerInput, -1f, 1f)) * carveDrag * speed * dt;
            return Mathf.Max(0f, speed - loss);
        }
    }
}

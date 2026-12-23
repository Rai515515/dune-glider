// T52: pure math for blinking, talking mouths, head turns and swinging cloth bones. Covered by LifeMathTests.
using UnityEngine;

namespace DuneGlider.Animation
{
    public static class LifeMath
    {
        public const float BlinkSeconds = 0.15f;

        // Pause until the next blink: 2-6 s from a 0..1 random number.
        public static float NextBlinkDelay(float random01)
        {
            return 2f + 4f * Mathf.Clamp01(random01);
        }

        // Eyelid closing 0..1..0 over the blink. time = seconds since the blink started.
        public static float Blink01(float time)
        {
            if (time <= 0f || time >= BlinkSeconds) return 0f;
            return 1f - Mathf.Abs(time / BlinkSeconds * 2f - 1f);
        }

        // Uneven mouth movement 0..1 while talking (seconds since start, 0..1 phase per person).
        public static float Mouth01(float time, float phase)
        {
            float t = time + phase * 7f;
            float a = Mathf.Sin(t * 11f) * 0.5f + 0.5f;
            float b = Mathf.Sin(t * 4.3f + 1.7f) * 0.5f + 0.5f;
            return Mathf.Clamp01(a * (0.25f + 0.75f * b));
        }

        // Head yaw (degrees) toward a target seen from a body, limited to maxYaw. 0 when out of range or behind.
        public static float HeadYaw(Vector3 bodyForward, Vector3 toTarget, float range, float maxYaw)
        {
            toTarget.y = 0f;
            bodyForward.y = 0f;
            if (toTarget.sqrMagnitude < 0.01f || toTarget.magnitude > range) return 0f;
            float yaw = Vector3.SignedAngle(bodyForward, toTarget, Vector3.up);
            if (Mathf.Abs(yaw) > 110f) return 0f;
            return Mathf.Clamp(yaw, -maxYaw, maxYaw);
        }

        // Keeps a swinging direction within maxAngle degrees of its rest direction.
        public static Vector3 LimitSwing(Vector3 restDir, Vector3 dir, float maxAngle)
        {
            if (dir.sqrMagnitude < 1e-10f) return restDir.normalized;
            return Vector3.RotateTowards(restDir.normalized, dir.normalized, maxAngle * Mathf.Deg2Rad, 0f);
        }
    }
}

// Pure maths for the water/food meters (no scene objects, easy to test).
// Rahul's rule: meters can only hurt you after a long grace period at empty.
using UnityEngine;

namespace DuneGlider.Survival
{
    public static class SurvivalMath
    {
        public const float Max = 100f;

        // Lower a meter (0..100) by ratePerMinute, for deltaSeconds of time.
        public static float Drain(float value, float ratePerMinute, float deltaSeconds)
        {
            return Mathf.Clamp(value - ratePerMinute * deltaSeconds / 60f, 0f, Max);
        }

        // Raise a meter (drinking, eating). Never above 100.
        public static float Refill(float value, float amount)
        {
            return Mathf.Clamp(value + amount, 0f, Max);
        }

        // Rate per minute that empties a full meter in the given number of minutes.
        public static float RateForMinutes(float minutesToEmpty)
        {
            return minutesToEmpty <= 0f ? Max : Max / minutesToEmpty;
        }

        // Health damage per second from an empty meter.
        // Zero until the meter has been empty for longer than graceSeconds.
        public static float StarvationDamagePerSecond(float meter, float secondsAtZero,
                                                      float graceSeconds, float damagePerSecond)
        {
            if (meter > 0f) return 0f;
            if (secondsAtZero < graceSeconds) return 0f;
            return damagePerSecond;
        }

        public static bool IsLow(float value, float threshold = 25f)
        {
            return value < threshold;
        }
    }
}

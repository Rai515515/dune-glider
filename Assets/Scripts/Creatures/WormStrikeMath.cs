// T53: pure timing curves for the worm strike's sand burst. Covered by WormStrikeMathTests.
using UnityEngine;

namespace DuneGlider.Creatures
{
    public static class WormStrikeMath
    {
        public const float RiseSeconds = 0.35f;
        public const float HoldSeconds = 1.0f;
        public const float EndSeconds = 2.2f;

        // Height of the thrown sand, 0..1: shoots up fast, hangs, then sinks back.
        public static float Burst01(float time)
        {
            if (time <= 0f || time >= EndSeconds) return 0f;
            if (time < RiseSeconds)
            {
                float k = 1f - time / RiseSeconds;
                return 1f - k * k;
            }
            if (time < HoldSeconds) return 1f;
            float s = (time - HoldSeconds) / (EndSeconds - HoldSeconds);
            return 1f - s * s;
        }
    }
}

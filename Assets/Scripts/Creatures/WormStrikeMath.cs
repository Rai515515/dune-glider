// T53: pure timing curves for the worm strike's sand burst. Covered by WormStrikeMathTests.
using UnityEngine;

namespace DuneGlider.Creatures
{
    public static class WormStrikeMath
    {
        public const float RiseSeconds = 0.35f;
        public const float HoldSeconds = 1.0f;
        public const float EndSeconds = 2.2f;

        // T58: the worm comes up from this deep and sinks back to it, so it never pops into view.
        public const float HiddenDepth = 18f;    // m
        public const float ClimbSeconds = 0.5f;
        public const float SinkSeconds = 0.9f;

        // Metres below its normal place at "time" of a strike lasting "total" seconds.
        public static float Depth(float time, float total)
        {
            if (time <= 0f || time >= total) return HiddenDepth;
            if (time < ClimbSeconds)
            {
                float k = 1f - time / ClimbSeconds;
                return HiddenDepth * k * k;
            }
            float left = total - time;
            if (left >= SinkSeconds) return 0f;
            float s = 1f - left / SinkSeconds;
            return HiddenDepth * s * s;
        }

        // T76: for clips that rise by themselves: only the end sinks away.
        public static float SinkDepth(float time, float total)
        {
            return time < total * 0.5f ? 0f : Depth(time, total);
        }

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

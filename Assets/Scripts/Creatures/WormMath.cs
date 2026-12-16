// Pure math for the Burrower: how loud the player is and how alert the worm gets.
using UnityEngine;

namespace DuneGlider.Creatures
{
    public static class WormMath
    {
        public const float HearingRange = 250f;   // m

        public static float PlayerNoise(bool sliding, bool sprinting, float speed)
        {
            if (sliding) return 1f;
            if (speed <= 0.5f) return 0f;
            return sprinting ? 0.6f : 0.2f;
        }

        public static float AlertStep(float alert, float noise, bool onRock, float distance, float dt)
        {
            if (onRock) alert -= 0.25f * dt;
            else if (distance > HearingRange) alert -= 0.1f * dt;
            else if (noise > 0f) alert += noise * 0.12f * dt * (1f - distance / HearingRange * 0.5f);
            else alert -= 0.05f * dt;
            return Mathf.Clamp01(alert);
        }

        public static bool IsCaught(float distance, bool onRock)
        {
            return distance < 4f && !onRock;
        }
    }
}

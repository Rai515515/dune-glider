// Pure day/night math. time01: 0 = midnight, 0.25 = sunrise, 0.5 = noon, 0.75 = sunset.
using UnityEngine;

namespace DuneGlider.World
{
    public static class SunMath
    {
        public static float SunPitch(float time01)
        {
            return Mathf.Sin((time01 - 0.25f) * 2f * Mathf.PI) * 70f;
        }

        // 0 at night, 1 in the day, smooth around sunrise and sunset.
        public static float DayFactor(float time01)
        {
            float t = Mathf.InverseLerp(-6f, 10f, SunPitch(time01));
            return Mathf.SmoothStep(0f, 1f, t);
        }
    }
}

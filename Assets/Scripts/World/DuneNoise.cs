// Pure math for the desert's dune shape, used by DesertHeights.
// T61: long wandering ridges with a gentle windward side, a sharp crest, a steeper slip face and low
// saddles, plus small dunes across them. The old shape made straight 50-60 degree walls nobody could climb.
using UnityEngine;

namespace DuneGlider.World
{
    public static class DuneNoise
    {
        const float RidgeSpacing = 235f;   // m between the big ridges
        const float SmallSpacing = 61f;    // m between the small dunes
        const float RidgeShift = 64f;      // m: puts home level with the city and the tents off the crests

        // Height 0..1 at a world position.
        public static float Height01(float x, float z, int seed)
        {
            float s = seed;
            float bend = Mathf.PerlinNoise(x * 0.0021f + s, z * 0.0021f + 3f) * 150f
                       + Mathf.PerlinNoise(x * 0.0062f + 31f, z * 0.0062f + s) * 46f;
            float phase = (x + bend + z * 0.16f + RidgeShift) / RidgeSpacing;
            float ridge = Mathf.Floor(phase);

            // Each ridge rises and dips along its length, so there are low places to cross.
            float along = Mathf.PerlinNoise(z * 0.0047f + ridge * 17.3f + 5f, ridge * 9.1f + 2.5f);
            float tall = 0.34f + 0.66f * Mathf.SmoothStep(0f, 1f, (along - 0.25f) / 0.5f);

            float big = Mathf.PerlinNoise(x * 0.0015f + 100f + s, z * 0.0015f + 100f);

            float cross = (x * 0.55f + z + Mathf.PerlinNoise(x * 0.012f + 3f, z * 0.012f + s) * 38f) / SmallSpacing;
            float small = Profile(cross - Mathf.Floor(cross), 0.66f)
                        * Mathf.PerlinNoise(x * 0.006f + 61f, z * 0.006f + 17f);

            return Mathf.Clamp01(0.43f * Profile(phase - ridge, 0.64f) * tall + 0.36f * big + 0.055f * small);
        }

        // One dune from foot (0) to foot (1): slow climb to the crest, then the slip face.
        public static float Profile(float t, float crest)
        {
            float k = t < crest ? t / crest : (1f - t) / (1f - crest);
            return Mathf.Pow(Mathf.Clamp01(k), 1.6f);
        }
    }
}

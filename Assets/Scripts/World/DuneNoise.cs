// Pure math for the desert's dune shape, used by DesertTerrainBuilder.
using UnityEngine;

namespace DuneGlider.World
{
    public static class DuneNoise
    {
        // Height 0..1 at a world position. Dunes are long ridges across the wind (X).
        public static float Height01(float x, float z, int seed)
        {
            float warp = Mathf.PerlinNoise(x * 0.002f + seed, z * 0.002f) * 40f;
            float ridge = 1f - Mathf.Abs(Mathf.Sin((x + warp) * 0.012f
                                                   + Mathf.PerlinNoise(z * 0.004f, seed) * 3f));
            ridge *= ridge;
            float big = Mathf.PerlinNoise(x * 0.0015f + 100 + seed, z * 0.0015f + 100);
            return Mathf.Clamp01(0.55f * ridge * (0.5f + big) + 0.35f * big);
        }
    }
}

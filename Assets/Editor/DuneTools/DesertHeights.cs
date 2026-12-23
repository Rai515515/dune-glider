// T61: the shape of the desert: dunes, rock hills, level ground for home, camps and city, the oasis dip,
// and a last pass that lets sand settle, so no slope is too steep to climb.
using DuneGlider.World;
using UnityEngine;

namespace DuneTools
{
    public static class DesertHeights
    {
        const float RockFlat = 24f;         // m: level ground under the rock shelf
        const float SettleDegrees = 33f;    // the angle where real dry sand starts to slide
        const int SettlePasses = 60;

        static int Resolution;
        static float height;

        // x, z, level radius, radius where the dunes are untouched again (m).
        static readonly Vector4[] LevelPlaces =
        {
            new Vector4(CityLayout.HomeX, CityLayout.HomeZ, 15f, 62f),
            new Vector4(650f, 650f, 14f, 48f),       // tent A
            new Vector4(1000f, 1000f, 14f, 48f),     // tent B
            new Vector4(1250f, 1250f, 26f, 74f),     // rebel camp
            new Vector4(686f, 686f, 9f, 34f),        // safe rock at the worm's edge
            new Vector4(760f, 760f, 24f, 62f)        // oasis
        };

        // heights[z, x], each 0..1 of the terrain height.
        public static float[,] Build(int resolution, float size, float terrainHeight, int seed)
        {
            Resolution = resolution;
            height = terrainHeight;
            var h = new float[Resolution, Resolution];
            float step = size / (Resolution - 1);
            for (int iz = 0; iz < Resolution; iz++)
                for (int ix = 0; ix < Resolution; ix++)
                    h[iz, ix] = DuneNoise.Height01(ix * step, iz * step, seed) * 0.6f + 0.1f;
            SmoothHeights(h);
            foreach (var rock in DesertTerrainBuilder.Rocks) RaiseRockHill(h, step, rock);
            foreach (var p in LevelPlaces) Level(h, step, p);
            FlattenCity(h, step);
            Settle(h, step);
            ForCircle(DesertTerrainBuilder.Oasis, 30f, step, (ix, iz, d) =>
                h[iz, ix] = Mathf.Max(0f, h[iz, ix] - 8f / height * Mathf.SmoothStep(1f, 0f, d / 30f)));
            return h;
        }

        static void Level(float[,] h, float step, Vector4 place)
        {
            var centre = new Vector2(place.x, place.y);
            float sum = 0f;
            int count = 0;
            ForCircle(centre, place.z, step, (ix, iz, d) => { sum += h[iz, ix]; count++; });
            float top = sum / Mathf.Max(1, count);
            ForCircle(centre, place.w, step, (ix, iz, d) =>
                h[iz, ix] = Mathf.Lerp(top, h[iz, ix], Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(place.z, place.w, d))));
        }

        // Sand steeper than SettleDegrees slides down to its neighbours, a little in every pass.
        static void Settle(float[,] h, float step)
        {
            int n = Resolution;
            float most = Mathf.Tan(SettleDegrees * Mathf.Deg2Rad) * step / height;
            var move = new float[n, n];
            for (int pass = 0; pass < SettlePasses; pass++)
            {
                System.Array.Clear(move, 0, move.Length);
                for (int iz = 0; iz < n; iz++)
                    for (int ix = 0; ix < n; ix++)
                    {
                        float here = h[iz, ix];
                        if (ix + 1 < n)
                        {
                            float e = Extra(h[iz, ix + 1] - here, most);
                            move[iz, ix + 1] -= e;
                            move[iz, ix] += e;
                        }
                        if (iz + 1 < n)
                        {
                            float e = Extra(h[iz + 1, ix] - here, most);
                            move[iz + 1, ix] -= e;
                            move[iz, ix] += e;
                        }
                    }
                for (int iz = 0; iz < n; iz++)
                    for (int ix = 0; ix < n; ix++)
                        h[iz, ix] += move[iz, ix];
            }
            float steepest = 0f;
            for (int iz = 0; iz + 1 < n; iz++)
                for (int ix = 0; ix + 1 < n; ix++)
                {
                    float dx = h[iz, ix + 1] - h[iz, ix], dz = h[iz + 1, ix] - h[iz, ix];
                    steepest = Mathf.Max(steepest, Mathf.Sqrt(dx * dx + dz * dz));
                }
            Debug.Log("[DuneTools] steepest slope " +
                      (Mathf.Atan(steepest * height / step) * Mathf.Rad2Deg).ToString("0.0") + " deg");
        }

        static float Extra(float difference, float most)
        {
            if (difference > most) return (difference - most) * 0.24f;
            if (difference < -most) return (difference + most) * 0.24f;
            return 0f;
        }

        // T59: a broad uneven rise under each safe rock (it used to be a round, steep, flat-topped "cake").
        static void RaiseRockHill(float[,] h, float step, Vector2 rock)
        {
            float sum = 0f;
            int count = 0;
            ForCircle(rock, RockFlat, step, (ix, iz, d) => { sum += h[iz, ix]; count++; });
            float top = sum / Mathf.Max(1, count) + 3f / height;
            ForCircle(rock, 92f, step, (ix, iz, d) =>
            {
                Vector2 dir = d > 0.01f ? (new Vector2(ix * step, iz * step) - rock) / d : Vector2.right;
                float foot = 62f + 30f * Mathf.PerlinNoise(rock.x + dir.x * 1.4f + 5f, rock.y + dir.y * 1.4f + 5f);
                float w = 1f - Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(RockFlat, foot, d));
                h[iz, ix] = Mathf.Lerp(h[iz, ix], top, w);
            });
        }

        // T44: one level plateau under the whole walled city with smooth blended edges.
        static void FlattenCity(float[,] h, float step)
        {
            const float flatRadius = 89f;    // m: wall ring (85 m) and gate footprints sit on dead-flat ground
            const float blendRadius = 118f;  // m: smooth blend back to the natural dunes
            float cx = CityLayout.CenterX, cz = CityLayout.CenterZ;
            float sum = 0f;
            int count = 0;
            for (int iz = 0; iz < Resolution; iz++)
                for (int ix = 0; ix < Resolution; ix++)
                {
                    float dx = ix * step - cx, dz = iz * step - cz;
                    if (dx * dx + dz * dz <= flatRadius * flatRadius) { sum += h[iz, ix]; count++; }
                }
            if (count == 0) return;
            float level = sum / count;

            int minX = Mathf.Max(0, Mathf.FloorToInt((cx - blendRadius) / step));
            int maxX = Mathf.Min(Resolution - 1, Mathf.CeilToInt((cx + blendRadius) / step));
            int minZ = Mathf.Max(0, Mathf.FloorToInt((cz - blendRadius) / step));
            int maxZ = Mathf.Min(Resolution - 1, Mathf.CeilToInt((cz + blendRadius) / step));
            for (int iz = minZ; iz <= maxZ; iz++)
                for (int ix = minX; ix <= maxX; ix++)
                {
                    float dx = ix * step - cx, dz = iz * step - cz;
                    float d = Mathf.Sqrt(dx * dx + dz * dz);
                    if (d <= flatRadius) h[iz, ix] = level;
                    else if (d < blendRadius)
                    {
                        float t = (d - flatRadius) / (blendRadius - flatRadius);
                        float w = 1f - Mathf.SmoothStep(0f, 1f, t);
                        h[iz, ix] = Mathf.Lerp(h[iz, ix], level, w);
                    }
                }
            Debug.Log("[DuneTools] city plateau flatRadius=" + flatRadius + " blendRadius=" + blendRadius +
                      " level=" + (level * height).ToString("0.00") + "m");
        }

        // T43 item 8: one 3x3 weighted smoothing pass on the raw dune noise (before rock/oasis carving)
        // removes the small ridge steps while keeping the same dune shapes and places.
        static void SmoothHeights(float[,] h)
        {
            int n = h.GetLength(0);
            var tmp = new float[n, n];
            for (int iz = 0; iz < n; iz++)
                for (int ix = 0; ix < n; ix++)
                {
                    float sum = 0f, wsum = 0f;
                    for (int dz = -1; dz <= 1; dz++)
                        for (int dx = -1; dx <= 1; dx++)
                        {
                            int x = Mathf.Clamp(ix + dx, 0, n - 1);
                            int z = Mathf.Clamp(iz + dz, 0, n - 1);
                            float w = (dx == 0 ? 2f : 1f) * (dz == 0 ? 2f : 1f);
                            sum += h[z, x] * w;
                            wsum += w;
                        }
                    tmp[iz, ix] = sum / wsum;
                }
            for (int iz = 0; iz < n; iz++)
                for (int ix = 0; ix < n; ix++)
                    h[iz, ix] = tmp[iz, ix];
        }

        static void ForCircle(Vector2 centre, float radius, float step, System.Action<int, int, float> action)
        {
            int minX = Mathf.Max(0, Mathf.FloorToInt((centre.x - radius) / step));
            int maxX = Mathf.Min(Resolution - 1, Mathf.CeilToInt((centre.x + radius) / step));
            int minZ = Mathf.Max(0, Mathf.FloorToInt((centre.y - radius) / step));
            int maxZ = Mathf.Min(Resolution - 1, Mathf.CeilToInt((centre.y + radius) / step));
            for (int iz = minZ; iz <= maxZ; iz++)
                for (int ix = minX; ix <= maxX; ix++)
                {
                    float d = Vector2.Distance(new Vector2(ix * step, iz * step), centre);
                    if (d <= radius) action(ix, iz, d);
                }
        }
    }
}

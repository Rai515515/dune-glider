// Builds the 1.5 km desert terrain from code: dunes, three rock plateaus and the oasis dip.
using System.IO;
using DuneGlider.World;
using UnityEditor;
using UnityEngine;

namespace DuneTools
{
    public static class DesertTerrainBuilder
    {
        public const string Folder = "Assets/Generated/Slice";
        public const string DataPath = Folder + "/DesertTerrain.asset";
        // T45: two sand layers (fine ripple detail + large macro colour patches) to hide tiling.
        const string DetailTexturePath = Folder + "/SandDetail.png";
        const string MacroTexturePath = Folder + "/SandMacro.png";
        const string DetailLayerPath = Folder + "/SandDetail.terrainlayer";
        const string MacroLayerPath = Folder + "/SandMacro.terrainlayer";
        public static readonly Vector2 DetailTile = new Vector2(9f, 9f);
        public static readonly Vector2 MacroTile = new Vector2(61f, 61f);
        public const int AlphamapResolution = 512;
        const float Size = 1536f;
        const float Height = 140f;
        const int Resolution = 1025;   // T43 item 8: 1.5 m cells (was 513 / 3 m) so dune ridges are not staircases
        const int Seed = 7;

        public static readonly Vector2[] Rocks =
            { new Vector2(400f, 400f), new Vector2(1100f, 600f), new Vector2(700f, 1150f) };
        public const float RockRadius = 40f;
        public static readonly Vector2 Oasis = new Vector2(760f, 760f);

        [MenuItem("DuneTools/Build Desert Terrain")]
        public static void Build()
        {
            TestSceneBuilder.EnsureFolder(Folder);
            var heights = BuildHeights();

            foreach (var path in new[]
            {
                DataPath, Folder + "/SandPlaceholder.png", Folder + "/SandPlaceholder.terrainlayer",
                DetailTexturePath, MacroTexturePath, DetailLayerPath, MacroLayerPath
            })
                if (AssetDatabase.LoadAssetAtPath<Object>(path) != null) AssetDatabase.DeleteAsset(path);

            var data = new TerrainData();
            data.heightmapResolution = Resolution;   // set before size
            data.size = new Vector3(Size, Height, Size);
            data.SetHeights(0, 0, heights);
            AssetDatabase.CreateAsset(data, DataPath);

            var detail = new TerrainLayer { diffuseTexture = SandDetailTexture(), tileSize = DetailTile };
            AssetDatabase.CreateAsset(detail, DetailLayerPath);
            var macro = new TerrainLayer { diffuseTexture = SandMacroTexture(), tileSize = MacroTile };
            AssetDatabase.CreateAsset(macro, MacroLayerPath);
            data.terrainLayers = new[] { detail, macro };
            data.alphamapResolution = AlphamapResolution;
            data.SetAlphamaps(0, 0, BuildAlphamaps(AlphamapResolution));

            EditorUtility.SetDirty(data);
            AssetDatabase.SaveAssets();
            Debug.Log("[DuneTools] DESERT TERRAIN OK layers=2 detailTile=" + DetailTile + " macroTile=" + MacroTile);
        }

        // heights[z, x], each 0..1 of the terrain height.
        static float[,] BuildHeights()
        {
            var h = new float[Resolution, Resolution];
            float step = Size / (Resolution - 1);
            for (int iz = 0; iz < Resolution; iz++)
                for (int ix = 0; ix < Resolution; ix++)
                    h[iz, ix] = DuneNoise.Height01(ix * step, iz * step, Seed) * 0.6f + 0.1f;
            SmoothHeights(h);
            FlattenCity(h, step);

            foreach (var rock in Rocks)
            {
                float top = 0f;
                ForCircle(rock, RockRadius, step, (ix, iz, d) => top = Mathf.Max(top, h[iz, ix]));
                top += 6f / Height;
                ForCircle(rock, RockRadius + 12f, step, (ix, iz, d) =>
                    h[iz, ix] = Mathf.Lerp(top, h[iz, ix], Mathf.InverseLerp(RockRadius, RockRadius + 12f, d)));
            }

            ForCircle(Oasis, 30f, step, (ix, iz, d) =>
                h[iz, ix] = Mathf.Max(0f, h[iz, ix] - 8f / Height * Mathf.SmoothStep(1f, 0f, d / 30f)));
            return h;
        }

        // T44: one level plateau under the whole walled city with smooth blended edges.
        static void FlattenCity(float[,] h, float step)
        {
            const float flatRadius = 89f;    // m: wall ring (85 m) and gate footprints sit on dead-flat ground
            const float blendRadius = 112f;  // m: smooth blend back to the natural dunes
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
                      " level=" + (level * Height).ToString("0.00") + "m");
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

        // T45 layer 0: fine sand with irregular (warped) wind ripples + grain, seamless tile at 9 m.
        static Texture2D SandDetailTexture()
        {
            const int size = 512;
            const float TAU = Mathf.PI * 2f;
            var texture = new Texture2D(size, size, TextureFormat.RGB24, false);
            var pixels = new Color[size * size];
            var random = new System.Random(Seed);
            for (int y = 0; y < size; y++)
                for (int x = 0; x < size; x++)
                {
                    float u = x / (float)size, v = y / (float)size;
                    float grain = (float)random.NextDouble() * 0.075f - 0.0375f;
                    float warp = 0.85f * Mathf.Sin(TAU * (2f * v + 0.25f * Mathf.Sin(TAU * u)));
                    float ripple = Mathf.Sin(TAU * 5f * u + warp) * 0.55f
                                 + Mathf.Sin(TAU * (7f * v + 2f * u)) * 0.25f
                                 + Mathf.Sin(TAU * (3f * u - 4f * v)) * 0.20f;
                    ripple *= 0.020f;
                    float soft = Mathf.Sin(TAU * (u + 0.5f * v)) * 0.006f;
                    float t = grain + ripple + soft;
                    pixels[y * size + x] = new Color(0.845f + t, 0.690f + t * 0.90f, 0.475f + t * 0.78f);
                }
            return SaveTexture(DetailTexturePath, texture, pixels);
        }

        // T45 layer 1: large soft colour mottling, tile 61 m, keeps the mean sand colour.
        static Texture2D SandMacroTexture()
        {
            const int size = 256;
            const float TAU = Mathf.PI * 2f;
            var texture = new Texture2D(size, size, TextureFormat.RGB24, false);
            var pixels = new Color[size * size];
            for (int y = 0; y < size; y++)
                for (int x = 0; x < size; x++)
                {
                    float u = x / (float)size, v = y / (float)size;
                    float a = Mathf.Sin(TAU * u + 0.8f * Mathf.Sin(TAU * (v + 0.2f)));
                    float b = Mathf.Cos(TAU * v + 0.6f * Mathf.Sin(TAU * (u + 0.4f)));
                    float c = Mathf.Sin(TAU * (u + v));
                    float d = Mathf.Sin(TAU * (3f * u - 2f * v)) * 0.22f;
                    float n = a * 0.40f + b * 0.32f + c * 0.28f + d;
                    pixels[y * size + x] = new Color(0.845f + n * 0.040f, 0.690f + n * 0.036f, 0.475f + n * 0.032f);
                }
            return SaveTexture(MacroTexturePath, texture, pixels);
        }

        static Texture2D SaveTexture(string path, Texture2D texture, Color[] pixels)
        {
            texture.SetPixels(pixels);
            texture.Apply();
            File.WriteAllBytes(path, texture.EncodeToPNG());
            Object.DestroyImmediate(texture);
            AssetDatabase.ImportAsset(path, ImportAssetOptions.ForceUpdate);
            var tex = AssetDatabase.LoadAssetAtPath<Texture2D>(path);
            tex.wrapMode = TextureWrapMode.Repeat;
            return tex;
        }

        // Blend weights: detail layer 0 carries 60-82%, macro layer 1 the rest in soft patches.
        static float[,,] BuildAlphamaps(int res)
        {
            var map = new float[res, res, 2];
            for (int z = 0; z < res; z++)
                for (int x = 0; x < res; x++)
                {
                    float u = x / (float)(res - 1), v = z / (float)(res - 1);
                    float n = Mathf.PerlinNoise(u * 3.2f + 11.3f, v * 3.2f + 7.1f) * 0.65f
                            + Mathf.PerlinNoise(u * 7.0f + 3.4f, v * 7.0f + 1.8f) * 0.35f;
                    float detailWeight = Mathf.Lerp(0.60f, 0.82f, n);
                    map[z, x, 0] = detailWeight;
                    map[z, x, 1] = 1f - detailWeight;
                }
            return map;
        }
    }
}

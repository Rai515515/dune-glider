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
        const string TexturePath = Folder + "/SandPlaceholder.png";
        const string LayerPath = Folder + "/SandPlaceholder.terrainlayer";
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

            foreach (var path in new[] { DataPath, LayerPath })
                if (AssetDatabase.LoadAssetAtPath<Object>(path) != null) AssetDatabase.DeleteAsset(path);

            var data = new TerrainData();
            data.heightmapResolution = Resolution;   // set before size
            data.size = new Vector3(Size, Height, Size);
            data.SetHeights(0, 0, heights);
            AssetDatabase.CreateAsset(data, DataPath);

            var layer = new TerrainLayer { diffuseTexture = SandTexture(), tileSize = new Vector2(8f, 8f) };
            AssetDatabase.CreateAsset(layer, LayerPath);
            data.terrainLayers = new[] { layer };

            EditorUtility.SetDirty(data);
            AssetDatabase.SaveAssets();
            Debug.Log("[DuneTools] DESERT TERRAIN OK");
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

        static Texture2D SandTexture()
        {
            const int size = 256;
            var texture = new Texture2D(size, size, TextureFormat.RGB24, false);
            var random = new System.Random(Seed);
            for (int y = 0; y < size; y++)
                for (int x = 0; x < size; x++)
                {
                    float grain = (float)random.NextDouble() * 0.08f - 0.04f;
                    float ripple = Mathf.Sin((x + 6f * Mathf.Sin(y * Mathf.PI * 2f / size * 2f))
                                             * Mathf.PI * 2f / size * 12f) * 0.025f;
                    float v = grain + ripple;
                    texture.SetPixel(x, y, new Color(0.84f + v, 0.68f + v, 0.46f + v));
                }
            File.WriteAllBytes(TexturePath, texture.EncodeToPNG());
            Object.DestroyImmediate(texture);
            AssetDatabase.ImportAsset(TexturePath);
            return AssetDatabase.LoadAssetAtPath<Texture2D>(TexturePath);
        }
    }
}

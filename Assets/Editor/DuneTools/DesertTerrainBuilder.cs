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
        const int Resolution = 513;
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

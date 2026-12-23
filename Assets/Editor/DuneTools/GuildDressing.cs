// T63: makes the bare guild room look like an old cellar hall until the Duet room model exists:
// stone block walls, tiled floor, pillars, beams, a carpet, a desk, shelves and lamps you can see.
using UnityEngine;

namespace DuneTools
{
    public static class GuildDressing
    {
        const string Folder = DesertTerrainBuilder.Folder;

        public static void Build(Transform room, Vector3[] lampSpots, float height)
        {
            var blocks = Blocks("GuildBlocks", 4, 8, 0.5f, new Color(0.62f, 0.50f, 0.37f));
            var tiles = Blocks("GuildTiles", 4, 4, 0f, new Color(0.50f, 0.41f, 0.31f));
            Skin(room, "GuildFloor", tiles, new Vector2(9f, 9f));
            Skin(room, "GuildCeiling", blocks, new Vector2(8f, 8f));
            foreach (var wall in new[] { "GuildWall_N", "GuildWall_S", "GuildWall_E", "GuildWall_W" })
                Skin(room, wall, blocks, new Vector2(10f, 2f));

            var stone = SceneCommon.Lit(Folder, "GuildPillar", new Color(0.60f, 0.49f, 0.37f));
            stone.SetTexture("_BaseMap", blocks);
            stone.SetTextureScale("_BaseMap", new Vector2(0.6f, 2f));
            var trim = SceneCommon.Lit(Folder, "GuildTrim", new Color(0.44f, 0.35f, 0.26f));
            var wood = SceneCommon.Lit(Folder, "GuildWood", new Color(0.30f, 0.19f, 0.11f));
            foreach (float z in new[] { -11f, -1f, 4.2f, 9.5f })
            {
                foreach (float x in new[] { -7f, 7f })
                {
                    Part(room, stone, x, height * 0.5f, z, 0.9f, height, 0.9f, true);
                    Part(room, trim, x, 0.25f, z, 1.3f, 0.5f, 1.3f, true);
                    Part(room, trim, x, height - 0.75f, z, 1.3f, 0.35f, 1.3f, false);
                }
                Part(room, wood, 0f, height - 0.38f, z, 30f, 0.4f, 0.42f, false);
            }
            foreach (float x in new[] { -11f, 0f, 11f })
                Part(room, wood, x, height - 0.1f, 0f, 0.3f, 0.2f, 30f, false);

            var carpet = SceneCommon.Lit(Folder, "GuildCarpet", new Color(0.36f, 0.09f, 0.07f));
            var border = SceneCommon.Lit(Folder, "GuildCarpetEdge", new Color(0.66f, 0.48f, 0.20f));
            Part(room, border, 0f, 0.012f, 7.4f, 3.1f, 0.024f, 9.6f, false);
            Part(room, carpet, 0f, 0.018f, 7.4f, 2.7f, 0.032f, 9.2f, false);

            Desk(room, wood);
            foreach (float x in new[] { -14.4f, 14.4f }) Shelf(room, wood, trim, border, x);
            Lamps(room, lampSpots, height);
        }

        static void Desk(Transform room, Material wood)
        {
            Part(room, wood, 0f, 0.92f, 5.9f, 2.6f, 0.09f, 1.0f, true);
            foreach (float x in new[] { -1.1f, 1.1f }) Part(room, wood, x, 0.44f, 5.9f, 0.14f, 0.88f, 0.85f, false);
            Part(room, wood, 0f, 0.5f, 5.55f, 2.1f, 0.6f, 0.05f, false);
            var paper = SceneCommon.Lit(Folder, "GuildPaper", new Color(0.82f, 0.74f, 0.56f));
            Part(room, paper, -0.35f, 0.973f, 6.0f, 0.42f, 0.012f, 0.3f, false);
            Part(room, paper, 0.55f, 0.985f, 5.8f, 0.3f, 0.035f, 0.4f, false);
        }

        static void Shelf(Transform room, Material wood, Material jar, Material brass, float x)
        {
            foreach (float z in new[] { -6.5f, -1f })
            {
                foreach (float end in new[] { -1.9f, 1.9f }) Part(room, wood, x, 1.2f, z + end, 0.6f, 2.4f, 0.1f, true);
                for (int level = 0; level < 4; level++)
                {
                    float y = 0.25f + level * 0.65f;
                    Part(room, wood, x, y, z, 0.6f, 0.07f, 3.8f, true);
                    for (int i = 0; i < 6; i++)
                    {
                        if ((i * 5 + level * 3) % 7 == 0) continue;                    // a few empty places
                        float h = 0.18f + 0.06f * ((i * 3 + level) % 4);
                        Part(room, (i + level) % 3 == 0 ? brass : jar, x, y + 0.035f + h * 0.5f, z - 1.55f + i * 0.62f,
                            0.3f, h, 0.24f + 0.05f * (i % 3), false);
                    }
                }
            }
        }

        static void Lamps(Transform room, Vector3[] spots, float height)
        {
            var iron = SceneCommon.Lit(Folder, "GuildLampIron", new Color(0.10f, 0.09f, 0.08f));
            var glow = SceneCommon.Lit(Folder, "GuildLampGlow", new Color(1f, 0.72f, 0.38f));
            glow.EnableKeyword("_EMISSION");
            glow.SetColor("_EmissionColor", new Color(3.2f, 1.7f, 0.6f));
            foreach (var s in spots)
            {
                // The light itself sits just under the lamp, so the lamp does not shade it.
                float y = s.y + 0.3f;
                Part(room, iron, s.x, (y + height) * 0.5f, s.z, 0.04f, height - y, 0.04f, false);
                Part(room, iron, s.x, y + 0.2f, s.z, 0.42f, 0.06f, 0.42f, false);
                Part(room, glow, s.x, y, s.z, 0.26f, 0.34f, 0.26f, false);
                Part(room, iron, s.x, y - 0.2f, s.z, 0.36f, 0.05f, 0.36f, false);
            }
        }

        static void Skin(Transform room, string part, Texture2D picture, Vector2 tiles)
        {
            Transform t = room.Find(part);
            if (t == null) return;
            var mat = SceneCommon.Lit(Folder, part + "Skin", Color.white);
            mat.SetTexture("_BaseMap", picture);
            mat.SetTextureScale("_BaseMap", tiles);
            t.GetComponent<MeshRenderer>().sharedMaterial = mat;
        }

        // Rows of stone blocks with dark joints; every block has its own shade. Repeats without a seam.
        static Texture2D Blocks(string name, int across, int rows, float shift, Color colour)
        {
            const int size = 256;
            var tex = new Texture2D(size, size, TextureFormat.RGB24, true);
            var pixels = new Color[size * size];
            var random = new System.Random(rows * 31 + across);
            var shades = new float[across * rows];
            for (int i = 0; i < shades.Length; i++) shades[i] = 0.84f + 0.26f * (float)random.NextDouble();
            for (int y = 0; y < size; y++)
                for (int x = 0; x < size; x++)
                {
                    float v = y * rows / (float)size;
                    int row = (int)v;
                    float u = x * across / (float)size + (row % 2) * shift;
                    int col = (int)u % across;
                    float fu = u - Mathf.Floor(u), fv = v - row;
                    float edge = Mathf.Min(Mathf.Min(fu, 1f - fu) * size / across, Mathf.Min(fv, 1f - fv) * size / rows); // pixels
                    float joint = Mathf.SmoothStep(0.55f, 1f, Mathf.Clamp01(edge / 3f));
                    float grain = 0.95f + 0.1f * (float)random.NextDouble();
                    pixels[y * size + x] = colour * (shades[row * across + col] * joint * grain);
                }
            tex.SetPixels(pixels);
            tex.Apply();
            TestSceneBuilder.SaveAsset(tex, Folder + "/" + name + ".asset");
            return tex;
        }

        static void Part(Transform room, Material mat, float x, float y, float z, float sx, float sy, float sz, bool solid)
        {
            var go = SceneCommon.Shape(PrimitiveType.Cube, "GuildPart", mat, solid);
            go.transform.SetParent(room, false);
            go.transform.localPosition = new Vector3(x, y, z);
            go.transform.localScale = new Vector3(sx, sy, sz);
        }
    }
}

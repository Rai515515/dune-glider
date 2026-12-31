// T59: the three safe rocks as a low shelf of real rock pieces (they were one flat grey box each).
// The new SafeRockShelf model still takes over when its file exists (SliceSceneBuilder).
using DuneGlider.World;
using UnityEngine;

namespace DuneTools
{
    public static class SafeRockBuilder
    {
        struct Piece
        {
            public string Path;
            public float X, Z, Yaw, Wide, High;   // offset in m, turn in deg, scale across and up
        }

        static Piece P(string path, float x, float z, float yaw, float wide, float high)
        {
            return new Piece { Path = path, X = x, Z = z, Yaw = yaw, Wide = wide, High = high };
        }

        static readonly Piece[] Pieces =
        {
            P(ArtLookup.RockSlab, 0f, 0f, 20f, 4.2f, 1.0f),
            P(ArtLookup.RockSlab, 12f, 6f, 75f, 3.2f, 1.2f),
            P(ArtLookup.RockSlab, -11f, 8f, 140f, 3.4f, 0.9f),
            P(ArtLookup.RockSlab, -7f, -11f, 40f, 3.0f, 1.3f),
            P(ArtLookup.RockSlab, 9f, -11f, 110f, 3.1f, 1.0f),
            P(ArtLookup.RockCliffChunk, -3f, 18f, 5f, 1.2f, 0.7f),
            P(ArtLookup.Rock, 18f, -3f, 30f, 2.0f, 1.7f),
            P(ArtLookup.RockBoulderB, -18f, -2f, 200f, 1.9f, 1.6f),
            P(ArtLookup.Rock, 14f, 16f, 260f, 1.5f, 1.4f),
            P(ArtLookup.RockBoulderB, 1f, -18f, 80f, 1.6f, 1.3f)
        };

        public static void Build(Terrain terrain)
        {
            if (Art2.Has(Art2.SafeRock)) return;
            for (int r = 0; r < DesertTerrainBuilder.Rocks.Length; r++)
            {
                Vector2 c = DesertTerrainBuilder.Rocks[r];
                float turn = r * 115f;
                float cos = Mathf.Cos(turn * Mathf.Deg2Rad), sin = Mathf.Sin(turn * Mathf.Deg2Rad);
                for (int i = 0; i < Pieces.Length; i++)
                {
                    Piece p = Pieces[i];
                    float x = c.x + p.X * cos + p.Z * sin, z = c.y - p.X * sin + p.Z * cos;
                    var go = ArtLookup.Spawn(p.Path, PrimitiveType.Cube, new Vector3(4f, 1f, 4f),
                        new Color(0.68f, 0.55f, 0.42f), "SafeRock_" + (r + 1) + "_" + (i + 1));
                    go.transform.localScale = new Vector3(p.Wide, p.High, p.Wide);
                    SolidArt.Add(go);
                    foreach (var col in go.GetComponentsInChildren<Collider>(true))
                        col.gameObject.AddComponent<SafeZone>();
                    PlacementHelper.PlaceOnTerrain(terrain, go, x, z, p.Yaw + turn);
                }
            }
        }

        // T74: stepping stones across the worm's ground, never more than about 110 m apart. The pillar shows
        // them from far away.
        internal static readonly Vector2[] Islands =
        {
            new Vector2(905f, 800f), new Vector2(850f, 900f), new Vector2(960f, 880f), new Vector2(790f, 880f),
            new Vector2(930f, 965f), new Vector2(850f, 700f), new Vector2(1010f, 790f), new Vector2(700f, 900f),
            new Vector2(960f, 710f)
        };

        // T74: the rock groups A to F of SurroundingsBuilder and the single boulders: if it looks like rock, it saves you.
        static readonly Vector3[] Groups =    // x, z, size in m
        {
            new Vector3(522f, 129f, 42f), new Vector3(170f, 637f, 44f), new Vector3(560f, 1060f, 38f),
            new Vector3(930f, 429f, 42f), new Vector3(1210f, 900f, 38f), new Vector3(1080f, 1280f, 38f)
        };

        public static void BuildIslands(Terrain terrain)
        {
            for (int i = 0; i < Islands.Length; i++)
            {
                Vector2 c = Islands[i];
                float turn = i * 67f, wide = 2.3f + 0.25f * (i % 3);
                Solid(terrain, ArtLookup.RockSlab, "WormRock_" + (i + 1) + "_Slab", c, turn, new Vector3(wide, 1.1f, wide));
                Vector2 off = new Vector2(Mathf.Cos(turn), Mathf.Sin(turn)) * 5.2f;
                Solid(terrain, ArtLookup.RockPillar, "WormRock_" + (i + 1) + "_Pillar", c + off, turn + 40f,
                    Vector3.one * (0.85f + 0.12f * (i % 4)));
                if (i % 2 == 0)
                    Solid(terrain, ArtLookup.RockBoulderB, "WormRock_" + (i + 1) + "_Boulder", c - off, turn, Vector3.one * 1.2f);
            }
        }

        static void Solid(Terrain terrain, string path, string name, Vector2 at, float yaw, Vector3 scale)
        {
            var go = ArtLookup.Spawn(path, PrimitiveType.Cube, new Vector3(4f, 1f, 4f), new Color(0.68f, 0.55f, 0.42f), name);
            go.transform.localScale = scale;
            SolidArt.Add(go);
            foreach (var col in go.GetComponentsInChildren<Collider>(true)) col.gameObject.AddComponent<SafeZone>();
            PlacementHelper.PlaceOnTerrain(terrain, go, at.x, at.y, yaw);
        }

        static void Zone(Terrain terrain, string name, float x, float z, float size)
        {
            var go = new GameObject("SafeZone_" + name);
            go.transform.position = SliceSceneBuilder.OnGround(terrain, x, z, 0f);
            var box = go.AddComponent<BoxCollider>();
            box.isTrigger = true;
            box.size = new Vector3(size, 30f, size);
            go.AddComponent<SafeZone>();
        }

        // The whole shelf counts as rock, also the sand between the slabs.
        public static void BuildZones(Terrain terrain)
        {
            for (int i = 0; i < Islands.Length; i++) Zone(terrain, "Island_" + (i + 1), Islands[i].x, Islands[i].y, 17f);
            foreach (var p in SurroundingsBuilder.ScatterRocks) Zone(terrain, "Boulder", p.x, p.y, 9f);
            for (int i = 0; i < Groups.Length; i++) Zone(terrain, "Group_" + (i + 1), Groups[i].x, Groups[i].y, Groups[i].z);
            for (int r = 0; r < DesertTerrainBuilder.Rocks.Length; r++)
            {
                Vector2 c = DesertTerrainBuilder.Rocks[r];
                var go = new GameObject("SafeZone_Rock_" + (r + 1));
                go.transform.position = SliceSceneBuilder.OnGround(terrain, c.x, c.y, 0f);
                var box = go.AddComponent<BoxCollider>();
                box.isTrigger = true;
                box.size = new Vector3(40f, 30f, 40f);
                go.AddComponent<SafeZone>();
            }
        }
    }
}

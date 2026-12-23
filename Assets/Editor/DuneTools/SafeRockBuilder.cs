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

        // The whole shelf counts as rock, also the sand between the slabs.
        public static void BuildZones(Terrain terrain)
        {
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

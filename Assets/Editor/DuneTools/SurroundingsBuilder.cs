// T46: dresses the basin with existing art: oasis pool/bank/palms/reeds/grass/well, six rock
// clusters covering all Rock_* pieces plus a safe rock at the worm territory edge, sparse scatter,
// home sand drift and extra camp props. Every piece is flattened/grounded by PlacementHelper.
using DuneGlider.World;
using UnityEditor;
using UnityEngine;

namespace DuneTools
{
    public static class SurroundingsBuilder
    {
        static readonly Color Green = new Color(0.34f, 0.42f, 0.20f);
        static readonly Color Wood = new Color(0.55f, 0.42f, 0.28f);
        static readonly Color RockColour = new Color(0.68f, 0.55f, 0.42f);
        static readonly Color WaterColour = new Color(0.18f, 0.45f, 0.62f);

        public static void Build(Terrain terrain)
        {
            BuildOasis(terrain);
            BuildRockClusters(terrain);
            BuildSafeRockEdge(terrain);
            SafeRockBuilder.Build(terrain); // T59
            BuildScatter(terrain);
            BuildHomeDressing(terrain);
            BuildCampDressing(terrain);
            Debug.Log("[DuneTools] T46 surroundings built");
        }

        static void BuildOasis(Terrain terrain)
        {
            float cx = DesertTerrainBuilder.Oasis.x, cz = DesertTerrainBuilder.Oasis.y;
            var bank = Place(terrain, ArtLookup.PoolBank, new Vector3(15f, 1f, 10f), Wood,
                "OasisBank", cx, cz, 18f, Vector3.one);
            bool waterArt = AssetDatabase.LoadAssetAtPath<GameObject>(ArtLookup.OasisWater) != null;
            var water = ArtLookup.Spawn(ArtLookup.OasisWater, PrimitiveType.Cylinder,
                new Vector3(11f, 0.1f, 6.5f), WaterColour, "OasisWater");
            // Child of the bank: same origin/yaw (water plane sits below the bank rim) and it
            // follows the bank when FlattenAndGround() settles the pad height.
            water.transform.SetParent(bank.transform, false);
            water.transform.position = bank.transform.position;
            water.transform.rotation = bank.transform.rotation;
            if (!waterArt) water.transform.localScale = new Vector3(11f, 0.1f, 6.5f);
            // The art water material is very dark; give the pool a readable blue surface.
            var waterMat = SceneCommon.Lit(DesertTerrainBuilder.Folder, "OasisWaterMat",
                new Color(0.09f, 0.40f, 0.55f));
            waterMat.SetFloat("_Smoothness", 0.8f);
            waterMat.SetFloat("_Metallic", 0.05f);
            waterMat.EnableKeyword("_EMISSION");
            waterMat.SetColor("_EmissionColor", new Color(0.02f, 0.09f, 0.12f));
            foreach (var r in water.GetComponentsInChildren<Renderer>(true)) r.sharedMaterial = waterMat;
            // T46 polish: the art water plane can be hidden under the bank rim; a flat blue surface
            // just below the rim guarantees the pool reads as water from every angle.
            var bankBounds = new Bounds(bank.transform.position, Vector3.zero);
            bool bankAny = false;
            foreach (var br in bank.GetComponentsInChildren<Renderer>(true))
            {
                if (!bankAny) { bankBounds = br.bounds; bankAny = true; }
                else bankBounds.Encapsulate(br.bounds);
            }
            float surfaceY = bankBounds.min.y + bankBounds.size.y * 0.88f;
            var surface = SceneCommon.Shape(PrimitiveType.Cylinder, "OasisPoolSurface", waterMat, false);
            surface.transform.position = new Vector3(bankBounds.center.x, surfaceY, bankBounds.center.z);
            surface.transform.rotation = Quaternion.Euler(0f, 18f, 0f);
            surface.transform.localScale = new Vector3(9.6f, 0.02f, 5.7f);
            surface.transform.SetParent(bank.transform, true); // T73: moves with the bank
            var drink = water.AddComponent<Interactable>();
            drink.prompt = "Drink water";
            drink.range = 8f;
            water.AddComponent<WaterSource>();

            PlaceAround(terrain, cx, cz, ArtLookup.PalmTall, "OasisPalm_Tall", 200f, 14.5f, 20f, 1.0f, Green);
            PlaceAround(terrain, cx, cz, ArtLookup.PalmLeaning, "OasisPalm_Leaning", 20f, 15f, 160f, 1.0f, Green);
            PlaceAround(terrain, cx, cz, ArtLookup.PalmYoung, "OasisPalm_Young", 120f, 13.5f, 300f, 1.15f, Green);
            PlaceAround(terrain, cx, cz, ArtLookup.Well, "OasisWell", 300f, 16f, 55f, 1.0f, Wood);

            float[] reedAngles = { 25f, 58f, 105f, 152f, 218f, 275f, 325f, 348f };
            float[] reedRadii = { 9.6f, 10.2f, 9.8f, 10.4f, 9.9f, 10.1f, 9.5f, 10.3f };
            for (int i = 0; i < reedAngles.Length; i++)
                PlaceAround(terrain, cx, cz, ArtLookup.ReedClump, "OasisReed_" + (i + 1),
                    reedAngles[i], reedRadii[i], reedAngles[i] + 90f, 0.9f + 0.06f * (i % 4), Green);

            for (int i = 0; i < 12; i++)
            {
                float angle = i * 31f + 7f;
                float radius = 12f + (i * 7) % 9;
                PlaceAround(terrain, cx, cz, ArtLookup.GrassTuft, "OasisGrass_" + (i + 1),
                    angle, radius, i * 47f, 1.0f + 0.07f * (i % 4), Green);
            }
        }

        static void BuildRockClusters(Terrain terrain)
        {
            // Six pieces of every Rock_* type spread over the basin, away from towns and camps.
            Place(terrain, ArtLookup.RockArch, new Vector3(12f, 6f, 3f), RockColour, "RockCluster_A_Arch", 520f, 130f, 30f, Vector3.one);
            Place(terrain, ArtLookup.Rock, new Vector3(4f, 2f, 3f), RockColour, "RockCluster_A_BoulderA", 508f, 139f, 65f, Vector3.one * 1.7f);
            Place(terrain, ArtLookup.RockBoulderB, new Vector3(3f, 2f, 3f), RockColour, "RockCluster_A_BoulderB", 533f, 137f, 20f, Vector3.one * 1.4f);
            Place(terrain, ArtLookup.RockPillar, new Vector3(3f, 6f, 3f), RockColour, "RockCluster_A_Pillar", 538f, 124f, 10f, Vector3.one * 0.9f);
            Place(terrain, ArtLookup.RockSlab, new Vector3(5f, 1f, 4f), RockColour, "RockCluster_A_Slab", 514f, 118f, 15f, Vector3.one * 1.4f);

            Place(terrain, ArtLookup.RockCliffChunk, new Vector3(10f, 6f, 8f), RockColour, "RockCluster_B_Cliff", 170f, 640f, 75f, Vector3.one * 1.1f);
            Place(terrain, ArtLookup.Rock, new Vector3(4f, 2f, 3f), RockColour, "RockCluster_B_BoulderA", 153f, 648f, 130f, Vector3.one * 1.8f);
            Place(terrain, ArtLookup.RockBoulderB, new Vector3(3f, 2f, 3f), RockColour, "RockCluster_B_BoulderB", 186f, 647f, 40f, Vector3.one * 1.5f);
            Place(terrain, ArtLookup.RockPillar, new Vector3(3f, 6f, 3f), RockColour, "RockCluster_B_Pillar", 158f, 626f, 200f, Vector3.one * 0.9f);
            Place(terrain, ArtLookup.RockSlab, new Vector3(5f, 1f, 4f), RockColour, "RockCluster_B_Slab", 185f, 628f, 60f, Vector3.one * 1.5f);

            Place(terrain, ArtLookup.RockArch, new Vector3(12f, 6f, 3f), RockColour, "RockCluster_C_Arch", 560f, 1060f, 150f, Vector3.one * 0.85f);
            Place(terrain, ArtLookup.RockPillar, new Vector3(3f, 6f, 3f), RockColour, "RockCluster_C_PillarA", 548f, 1052f, 10f, Vector3.one * 0.8f);
            Place(terrain, ArtLookup.RockPillar, new Vector3(3f, 6f, 3f), RockColour, "RockCluster_C_PillarB", 572f, 1066f, 90f, Vector3.one * 0.65f);
            Place(terrain, ArtLookup.Rock, new Vector3(4f, 2f, 3f), RockColour, "RockCluster_C_BoulderA", 570f, 1050f, 20f, Vector3.one * 1.4f);
            Place(terrain, ArtLookup.RockBoulderB, new Vector3(3f, 2f, 3f), RockColour, "RockCluster_C_BoulderB", 548f, 1072f, 180f, Vector3.one * 1.2f);

            Place(terrain, ArtLookup.RockCliffChunk, new Vector3(10f, 6f, 8f), RockColour, "RockCluster_D_Cliff", 930f, 430f, 200f, Vector3.one * 0.9f);
            Place(terrain, ArtLookup.Rock, new Vector3(4f, 2f, 3f), RockColour, "RockCluster_D_BoulderA", 915f, 438f, 70f, Vector3.one * 1.5f);
            Place(terrain, ArtLookup.RockBoulderB, new Vector3(3f, 2f, 3f), RockColour, "RockCluster_D_BoulderB", 945f, 436f, 110f, Vector3.one * 1.3f);
            Place(terrain, ArtLookup.RockSlab, new Vector3(5f, 1f, 4f), RockColour, "RockCluster_D_Slab", 938f, 419f, 25f, Vector3.one * 1.6f);
            Place(terrain, ArtLookup.RockPillar, new Vector3(3f, 6f, 3f), RockColour, "RockCluster_D_Pillar", 915f, 422f, 55f, Vector3.one * 0.7f);

            Place(terrain, ArtLookup.RockArch, new Vector3(12f, 6f, 3f), RockColour, "RockCluster_E_Arch", 1210f, 900f, 260f, Vector3.one * 0.95f);
            Place(terrain, ArtLookup.RockPillar, new Vector3(3f, 6f, 3f), RockColour, "RockCluster_E_Pillar", 1197f, 893f, 45f, Vector3.one * 0.9f);
            Place(terrain, ArtLookup.Rock, new Vector3(4f, 2f, 3f), RockColour, "RockCluster_E_BoulderA", 1200f, 910f, 10f, Vector3.one * 1.6f);
            Place(terrain, ArtLookup.RockSlab, new Vector3(5f, 1f, 4f), RockColour, "RockCluster_E_Slab", 1222f, 910f, 80f, Vector3.one * 1.5f);
            Place(terrain, ArtLookup.RockBoulderB, new Vector3(3f, 2f, 3f), RockColour, "RockCluster_E_BoulderB", 1223f, 889f, 160f, Vector3.one * 1.4f);

            Place(terrain, ArtLookup.RockCliffChunk, new Vector3(10f, 6f, 8f), RockColour, "RockCluster_F_Cliff", 1080f, 1280f, 320f, Vector3.one * 0.75f);
            Place(terrain, ArtLookup.RockPillar, new Vector3(3f, 6f, 3f), RockColour, "RockCluster_F_Pillar", 1092f, 1268f, 20f, Vector3.one * 0.85f);
            Place(terrain, ArtLookup.Rock, new Vector3(4f, 2f, 3f), RockColour, "RockCluster_F_BoulderA", 1066f, 1272f, 90f, Vector3.one * 1.4f);
            Place(terrain, ArtLookup.RockBoulderB, new Vector3(3f, 2f, 3f), RockColour, "RockCluster_F_BoulderB", 1093f, 1291f, 40f, Vector3.one * 1.3f);
            Place(terrain, ArtLookup.RockSlab, new Vector3(5f, 1f, 4f), RockColour, "RockCluster_F_Slab", 1068f, 1291f, 35f, Vector3.one * 1.3f);
        }

        // T46: rock safe-zone just outside the worm territory edge (~232 m from its 850,850 centre),
        // between Checkpoint Tent A and the oasis. The wide slab has a walk-on collider + SafeZone.
        static void BuildSafeRockEdge(Terrain terrain)
        {
            var slab = Place(terrain, ArtLookup.RockSlab, new Vector3(11f, 1f, 9f), RockColour,
                "SafeRockEdge_Slab", 686f, 686f, 25f, new Vector3(2.2f, 1.2f, 2.2f));
            AddLocalBoxCollider(slab);
            slab.AddComponent<SafeZone>();
            // Keep the safe ledge simple: the big slab is the walk-on safe rock. Extra tall rocks
            // around it cut stepped shelves into the steep dune, so the six rock clusters A-F
            // carry the other Rock_* types instead.
        }

        static readonly Vector2[] ScatterGrass =
        {
            new Vector2(452f, 300f), new Vector2(475f, 360f), new Vector2(520f, 470f),
            new Vector2(585f, 555f), new Vector2(610f, 580f), new Vector2(695f, 620f),
            new Vector2(720f, 820f), new Vector2(620f, 780f), new Vector2(800f, 670f),
            new Vector2(880f, 760f), new Vector2(930f, 880f), new Vector2(960f, 950f),
            new Vector2(1080f, 1050f), new Vector2(1130f, 1120f), new Vector2(1200f, 1190f),
            new Vector2(460f, 390f), new Vector2(600f, 430f), new Vector2(820f, 1050f)
        };

        static readonly Vector2[] ScatterRocks =
        {
            new Vector2(480f, 190f), new Vector2(150f, 420f), new Vector2(350f, 760f),
            new Vector2(500f, 880f), new Vector2(840f, 330f), new Vector2(1050f, 780f),
            new Vector2(1160f, 1180f), new Vector2(760f, 1250f)
        };

        static void BuildScatter(Terrain terrain)
        {
            for (int i = 0; i < ScatterGrass.Length; i++)
            {
                var p = ScatterGrass[i];
                Place(terrain, ArtLookup.GrassTuft, new Vector3(1f, 0.6f, 1f), Green,
                    "ScatterGrass_" + (i + 1), p.x, p.y, i * 53f, Vector3.one * (0.9f + 0.08f * (i % 4)));
            }
            for (int i = 0; i < ScatterRocks.Length; i++)
            {
                var p = ScatterRocks[i];
                string path = i % 2 == 0 ? ArtLookup.Rock : ArtLookup.RockBoulderB;
                Place(terrain, path, new Vector3(3f, 2f, 3f), RockColour,
                    "ScatterRock_" + (i + 1), p.x, p.y, i * 71f, Vector3.one * (0.55f + 0.06f * (i % 4)));
            }
        }

        static void BuildHomeDressing(Terrain terrain)
        {
            // The home dome and yard are already dressed by WorldPlacesBuilder. The old sand-drift
            // piece left a hard circular skirt edge on the flat home pad, so it is not used.
        }

        static void BuildCampDressing(Terrain terrain)
        {
            // Extra camp props around Checkpoint Tent A, Tent B and the rebel camp perimeter.
            Place(terrain, ArtLookup.SupplyPile, new Vector3(3.5f, 2f, 3.5f), Wood,
                "CampProp_TentA_Supply", 656f, 643f, 20f, Vector3.one);
            Place(terrain, ArtLookup.WindScreen, new Vector3(5f, 1.8f, 1f), Wood,
                "CampProp_TentA_Screen", 641f, 656f, 45f, Vector3.one);
            Place(terrain, ArtLookup.Banner, new Vector3(3.2f, 5.2f, 2.9f), new Color(0.75f, 0.25f, 0.18f),
                "CampProp_TentA_Banner", 644f, 645f, 20f, Vector3.one * 0.9f);

            Place(terrain, ArtLookup.SupplyPile, new Vector3(3.5f, 2f, 3.5f), Wood,
                "CampProp_TentB_Supply", 1006f, 993f, -30f, Vector3.one);
            Place(terrain, ArtLookup.WindScreen, new Vector3(5f, 1.8f, 1f), Wood,
                "CampProp_TentB_Screen", 991f, 1006f, 50f, Vector3.one);

            Place(terrain, ArtLookup.SupplyPile, new Vector3(3.5f, 2f, 3.5f), Wood,
                "CampProp_Rebel_SupplyA", 1262f, 1262f, 35f, Vector3.one);
            Place(terrain, ArtLookup.SupplyPile, new Vector3(3.5f, 2f, 3.5f), Wood,
                "CampProp_Rebel_SupplyB", 1234f, 1265f, 80f, Vector3.one);
            Place(terrain, ArtLookup.WindScreen, new Vector3(5f, 1.8f, 1f), Wood,
                "CampProp_Rebel_Screen", 1265f, 1263f, 120f, Vector3.one);
            Place(terrain, ArtLookup.Banner, new Vector3(3.2f, 5.2f, 2.9f), new Color(0.75f, 0.25f, 0.18f),
                "CampProp_Rebel_Banner", 1233f, 1240f, 20f, Vector3.one);
            Place(terrain, ArtLookup.Campfire, new Vector3(3.4f, 1.3f, 3.8f), Wood,
                "CampProp_Rebel_Fire", 1252f, 1265f, 0f, Vector3.one);
        }

        static void AddLocalBoxCollider(GameObject go)
        {
            Transform root = go.transform;
            bool any = false;
            Vector3 min = Vector3.one * float.MaxValue, max = Vector3.one * float.MinValue;
            foreach (var r in go.GetComponentsInChildren<Renderer>(true))
            {
                Bounds lb = r.localBounds;
                if (lb.size.sqrMagnitude < 1e-9f) continue;
                for (int i = 0; i < 8; i++)
                {
                    Vector3 sign = new Vector3((i & 1) == 0 ? -1f : 1f, (i & 2) == 0 ? -1f : 1f,
                        (i & 4) == 0 ? -1f : 1f);
                    Vector3 w = r.transform.TransformPoint(lb.center + Vector3.Scale(lb.extents, sign));
                    Vector3 l = root.InverseTransformPoint(w);
                    min = Vector3.Min(min, l);
                    max = Vector3.Max(max, l);
                    any = true;
                }
            }
            if (!any) return;
            var box = go.AddComponent<BoxCollider>();
            box.center = (min + max) * 0.5f;
            box.size = max - min;
        }

        static void PlaceAround(Terrain terrain, float cx, float cz, string path, string name,
            float angleDeg, float radius, float yaw, float scale, Color colour)
        {
            float a = angleDeg * Mathf.Deg2Rad;
            float x = cx + Mathf.Cos(a) * radius, z = cz + Mathf.Sin(a) * radius;
            Place(terrain, path, new Vector3(2f, 2f, 2f), colour, name, x, z, yaw, Vector3.one * scale);
        }

        static GameObject Place(Terrain terrain, string path, Vector3 fallbackSize, Color colour,
            string name, float x, float z, float yaw, Vector3 scale)
        {
            bool art = AssetDatabase.LoadAssetAtPath<GameObject>(path) != null;
            var go = ArtLookup.Spawn(path, PrimitiveType.Cube, fallbackSize, colour, name);
            if (art) go.transform.localScale = scale;
            if (art && name.StartsWith("RockCluster_")) SolidArt.Add(go); // T57: rocks are solid
            return PlacementHelper.PlaceOnTerrain(terrain, go, x, z, yaw);
        }
    }
}

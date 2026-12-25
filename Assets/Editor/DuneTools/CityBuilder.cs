// T44: builds the dense walled city from CityLayout data: plateau wall ring, gate, streets,
// packed houses, square stalls, guild hall and city NPCs, all grounded through PlacementHelper.
using DuneGlider.Animation;
using DuneGlider.World;
using UnityEditor;
using UnityEngine;

namespace DuneTools
{
    public static class CityBuilder
    {
        const string Folder = DesertTerrainBuilder.Folder;

        public static void Build(Terrain terrain)
        {
            var slots = CityLayout.BuildHouseSlots();
            BuildWalls(terrain);
            BuildGuild(terrain);
            BuildStalls(terrain);
            BuildHouses(terrain, slots);
            CityFillBuilder.Build(terrain); // T59
            Debug.Log("[DuneTools] city: walls=" + CityLayout.WallSegments + " houses=" + slots.Count +
                      " stalls=" + CityLayout.StallAngles.Length + " wallRadius=" + CityLayout.WallRadius +
                      " gateDeg=" + CityLayout.GateAngleDeg.ToString("0.00"));
        }

        static void BuildWalls(Terrain terrain)
        {
            var walls = Art2.Variants(ArtLookup.CityWall); // T54: plus WallSegmentB/C when they exist
            for (int i = 0; i < CityLayout.WallSegments; i++)
            {
                float angleOffset = i * CityLayout.WallStepDeg;
                Vector2 p = CityLayout.Point(angleOffset, CityLayout.WallRadius);
                if (i == 0)
                {
                    Place(terrain, ArtLookup.CityGate, new Vector3(13.4f, 10.5f, 5.3f),
                        new Color(0.7f, 0.58f, 0.42f), "CityGate", p.x, p.y, CityLayout.GateYaw,
                        new Vector3(CityLayout.GateScaleX, 1f, 1f));
                }
                else
                {
                    Place(terrain, walls[ArtRules.VariantIndex(i, walls.Count)], new Vector3(15.2f, 6.7f, 2.2f),
                        new Color(0.62f, 0.52f, 0.4f), "CityWall_" + i, p.x, p.y,
                        CityLayout.WallYaw(i), new Vector3(CityLayout.WallScaleX * 1.04f, 1f, 1f)); // T57: small overlap, no light gaps
                }
            }
        }

        static void BuildGuild(Terrain terrain)
        {
            Vector2 g = CityLayout.GuildPosition;
            Place(terrain, ArtLookup.GuildHall, new Vector3(8f, 8.2f, 9.6f),
                new Color(0.72f, 0.6f, 0.45f), "GuildHall", g.x, g.y, CityLayout.GuildYaw);
        }

        static void BuildStalls(Terrain terrain)
        {
            for (int i = 0; i < CityLayout.StallAngles.Length; i++)
            {
                Vector2 p = CityLayout.StallPosition(i);
                // T76: gear, water, goods and cloth each have their own stall (same order as SellerArt).
                string own = ArtLookup.Root + "env_city/fbx/" + new[] { "StallGear", "StallWater", "MarketStall", "StallCloth" }[i % 4] + ".fbx";
                Place(terrain, Art2.Has(own) ? own : ArtLookup.MarketStall, new Vector3(4.2f, 2.4f, 2.9f),
                    new Color(0.8f, 0.55f, 0.35f), "MarketStall_" + (i + 1), p.x, p.y,
                    CityLayout.StallYaw(i));
            }
        }

        static void BuildHouses(Terrain terrain, System.Collections.Generic.List<CityLayout.HouseSlot> slots)
        {
            int small = 0, tall = 0;
            var smallArt = Art2.Variants(ArtLookup.CityHouse); // T54: plus HouseSmallB/C, HouseTallB/C
            var tallArt = Art2.Variants(ArtLookup.CityHouseTwoStorey);
            foreach (var s in slots)
            {
                if (s.Tall)
                {
                    tall++;
                    Place(terrain, tallArt[ArtRules.VariantIndex(tall, tallArt.Count)], new Vector3(6.9f, 8.3f, 5f),
                        new Color(0.72f, 0.58f, 0.42f), "HouseTall_" + tall, s.X, s.Z, s.Yaw);
                }
                else
                {
                    small++;
                    Place(terrain, smallArt[ArtRules.VariantIndex(small, smallArt.Count)], new Vector3(4.2f, 3.6f, 5.4f),
                        new Color(0.78f, 0.64f, 0.46f), "HouseSmall_" + small, s.X, s.Z, s.Yaw);
                }
            }
        }

        public static void BuildNpcs(Terrain terrain)
        {
            string[] sellerNames = { "GearSeller", "FoodSeller", "FoodSeller_2", "GearSeller_2" };
            string[] speakers = { "Nara, Gear Seller", "Bram, Water Seller", "Mira, Date Seller", "Tavi, Strap Mender" };
            string[][] sellerLines =
            {
                new[] { "Need supplies for the road?", "Sora|Water, something to eat, and something that won't break when I fall.",
                        "Then you've come to the right place." },
                new[] { "Water first, talk later.", "A full skin is worth more than gold past the east wall.",
                        "The oasis is your best stop on the long run." },
                new[] { "Sweet dates, picked before dawn.", "One handful keeps a courier moving to the next camp.",
                        "The north alley stalls open first." },
                new[] { "A loose strap ends a good run.", "I mend leather and board rails by the old gate.",
                        "Ride light across the open sand." }
            };
            for (int i = 0; i < sellerNames.Length; i++)
            {
                Vector2 p = CityLayout.StallSellerPosition(i);
                float yaw = CityLayout.YawToward(p.x, p.y, CityLayout.CenterX, CityLayout.CenterZ);
                SpawnNpc(terrain,
                    sellerNames[i].StartsWith("Food") ? ArtLookup.FoodSeller : ArtLookup.GearSeller,
                    new Color(0.75f, 0.55f, 0.25f), sellerNames[i], p.x, p.y, yaw, speakers[i], sellerLines[i]);
            }

            Vector2 gate = CityLayout.GatePoint;
            Vector2 outward = CityLayout.Outward;
            Vector2 side = CityLayout.SideDir;
            float outwardYaw = Mathf.Atan2(outward.x, outward.y) * Mathf.Rad2Deg;
            string[][] guardLines =
            {
                new[] { "Gate stays open while the sun is up.", "Past the walls, the sand decides who passes.",
                        "Keep your board close at night." },
                new[] { "No trouble inside the walls.", "The desert is quiet until it isn't.",
                        "Mind the rumble out there." }
            };
            for (int i = 0; i < 2; i++)
            {
                float sign = i == 0 ? -1f : 1f;
                float gx = gate.x - outward.x * 5f + side.x * (3.2f * sign);
                float gz = gate.y - outward.y * 5f + side.y * (3.2f * sign);
                SpawnNpc(terrain, ArtLookup.CityGuard, new Color(0.35f, 0.4f, 0.5f), "CityGuard_" + (i + 1),
                    gx, gz, outwardYaw, "Gate Guard", guardLines[i]);
            }

            string[][] villagerLines =
            {
                new[] { "I came out to watch the boarders.", "They say the powder mends bones.",
                        "I just hope they come back by dark." },
                new[] { "My cousin runs deliveries to the far dunes.", "Never outrun what lives under the sand.",
                        "Find rock if the ground starts to shake." },
                new[] { "The guild hall is beside the square.", "The stair down is just past its front door.",
                        "Warm lamps inside, they say." },
                new[] { "Main street fills up before noon.", "DomeHall has stood here longer than the wall.",
                        "Mind the carts by the stalls." },
                new[] { "The west alley is quiet this morning.", "We keep water jars in the shade there.",
                        "Better than walking under the open sun." },
                new[] { "North alley smells of bread and clay.", "A good place to buy dates for the road.",
                        "Keep to the middle when the stalls open." }
            };
            // T80: the townspeople take turns; Duet's next ones join as soon as their files are here.
            var people = new System.Collections.Generic.List<string> { ArtLookup.Villager };
            foreach (var who in new[] { "A", "B", "C", "D" })
            {
                string art = ArtLookup.Root + "npc_town_" + who.ToLowerInvariant() + "/fbx/Town" + who + ".fbx";
                if (Art2.Has(art)) people.Add(art);
            }
            for (int i = 0; i < CityLayout.VillagerSpots.Length; i++)
            {
                Vector2 spot = CityLayout.VillagerSpots[i];
                Vector2 p = CityLayout.Point(spot.x, spot.y);
                float yaw = CityLayout.YawToward(p.x, p.y, CityLayout.CenterX, CityLayout.CenterZ);
                SpawnNpc(terrain, people[i % people.Count], new Color(0.6f, 0.55f, 0.45f), "Villager_" + (i + 1),
                    p.x, p.y, yaw, "Villager", villagerLines[i % villagerLines.Length]);
            }
        }

        static GameObject Place(Terrain terrain, string path, Vector3 fallbackSize, Color colour, string name,
            float x, float z, float yaw, Vector3 artScale = default(Vector3))
        {
            bool art = AssetDatabase.LoadAssetAtPath<GameObject>(path) != null;
            var go = ArtLookup.Spawn(path, PrimitiveType.Cube, fallbackSize, colour, name);
            if (art) go.transform.localScale = artScale == default(Vector3) ? Vector3.one : artScale;
            if (art) SolidArt.Add(go); // T57: walls, gate, houses, stalls and guild hall are solid
            return PlacementHelper.PlaceOnTerrain(terrain, go, x, z, yaw);
        }

        static GameObject SpawnNpc(Terrain terrain, string path, Color colour, string name, float x, float z,
            float yaw, string speaker, string[] lines)
        {
            float ground = PlacementHelper.Ground(terrain, x, z);
            bool art = AssetDatabase.LoadAssetAtPath<GameObject>(path) != null;
            var npc = ArtLookup.Spawn(path, PrimitiveType.Capsule, Vector3.one, colour, name);
            npc.transform.position = new Vector3(x, ground + (art ? 0f : 1f) + 0.03f, z);
            npc.transform.rotation = Quaternion.Euler(0f, yaw, 0f);
            var npcAnimator = npc.AddComponent<NpcAnimator>();
            npcAnimator.speaker = speaker;
            npcAnimator.isGuard = name.StartsWith("CityGuard");
            var animator = npc.GetComponentInChildren<Animator>(true);
            if (animator != null)
            {
                string ctrlPath = npcAnimator.isGuard ? AnimationBuilder.GuardControllerPath : AnimationBuilder.NpcControllerPath;
                var ctrl = AssetDatabase.LoadAssetAtPath<RuntimeAnimatorController>(ctrlPath);
                if (ctrl != null)
                {
                    animator.runtimeAnimatorController = ctrl;
                    animator.applyRootMotion = false;
                }
                npcAnimator.animator = animator;
            }
            var interact = npc.AddComponent<Interactable>();
            interact.prompt = "Talk to " + speaker;
            interact.range = 3f;
            var talk = npc.AddComponent<NpcTalk>();
            talk.speaker = speaker;
            talk.lines = lines;
            return npc;
        }
    }
}

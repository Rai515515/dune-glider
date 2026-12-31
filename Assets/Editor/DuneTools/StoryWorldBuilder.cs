// T84: how the world changes with the story: trade after the alliance, barricades in the war, patrols,
// the families at the quarry, peace, and the camera places of the ending. Only art that is already in the game.
using DuneGlider.Courier;
using DuneGlider.World;
using UnityEngine;

namespace DuneTools
{
    public static class StoryWorldBuilder
    {
        const string City = ArtLookup.Root + "env_city/fbx/", Flora = ArtLookup.Root + "env_flora/fbx/";
        const string TownA = ArtLookup.Root + "npc_town_a/fbx/TownA.fbx", TownB = ArtLookup.Root + "npc_town_b/fbx/TownB.fbx",
            TownC = ArtLookup.Root + "npc_town_c/fbx/TownC.fbx", TownD = ArtLookup.Root + "npc_town_d/fbx/TownD.fbx";

        static Vector2 Out => CityLayout.Outward;
        static Vector2 Side => CityLayout.SideDir;
        static Vector2 Gate => CityLayout.GatePoint;
        static Vector2 HessaSpot => CityLayout.Center + Out * 98f + Side * 14f;
        static Vector2 Oasis => DesertTerrainBuilder.Oasis;

        // ---------- things (before the sand is flattened) ----------
        public static void BuildProps(Terrain t)
        {
            // Trade between the settlements, from the alliance on.
            Prop(t, City + "JarGroup.fbx", "Trade_Jars", HessaSpot + Side * 5f - Out * 2f, HessaSpot, "ultimatum");
            Prop(t, City + "Trough.fbx", "Trade_Water", HessaSpot + Side * 8f + Out * 2f, HessaSpot, "ultimatum");
            for (int i = 0; i < 8; i++)      // the first green, in two rows
                Prop(t, Flora + "ShrubGreen.fbx", "First_Green_" + i, HessaSpot + Side * (12f + 2.2f * (i % 4)) + Out * (3f + 2.4f * (i / 4)),
                    HessaSpot + Side * i, "ultimatum");
            Prop(t, City + "BasketGroup.fbx", "Trade_Baskets", Oasis + new Vector2(-8.5f, -13.5f), Oasis, "ultimatum");
            Prop(t, City + "CrateStack.fbx", "Trade_Crates", Oasis + new Vector2(-11f, -11.5f), Oasis, "ultimatum");

            // Barricades while the war lasts.
            Vector2 post = StoryBuilder.Outpost;
            Prop(t, City + "RubbleCorner.fbx", "War_Rubble", post + new Vector2(-10f, -8f), post, "prepare", JobBook.WelcomeId);
            Prop(t, City + "HandCart.fbx", "War_Cart", post + new Vector2(-2f, -9.5f), post, "prepare", JobBook.WelcomeId);
            Prop(t, City + "CrateStack.fbx", "War_Crates", HessaSpot + Out * 9f - Side * 3f, HessaSpot, "prepare", JobBook.WelcomeId);
            Prop(t, City + "Firewood.fbx", "War_Wood", HessaSpot + Out * 10f + Side * 2f, HessaSpot, "prepare", JobBook.WelcomeId);

            // Peace: the vaults are open, the causeway is rebuilt.
            Prop(t, City + "HandCart.fbx", "Peace_Cart_1", Gate + Out * 9f - Side * 6f, Gate + Out * 30f, JobBook.WelcomeId);
            Prop(t, City + "CrateStack.fbx", "Peace_Crates", Gate + Out * 8f - Side * 9.5f, Gate + Out * 30f, JobBook.WelcomeId);
            Prop(t, ArtLookup.SupplyPile, "Peace_Supplies", Gate + Out * 13f - Side * 8.5f, Gate + Out * 30f, JobBook.WelcomeId);
            Prop(t, City + "HandCart.fbx", "Peace_Cart_2", post + new Vector2(-9f, -9f), post, JobBook.WelcomeId);
            Prop(t, ArtLookup.RockSlab, "Peace_Stone", post + new Vector2(-3f, -12f), post, JobBook.WelcomeId);
            LandmarkBuilder.Build(t);    // P4

            Prop(t, ArtLookup.Root + "env_guild/fbx/GuildDesk.fbx", "Council_Table", StoryBuilder.Centre + new Vector2(0f, -3f),
                StoryBuilder.Centre + new Vector2(0f, -10f), JobBook.WelcomeId);
        }

        internal static void Prop(Terrain t, string art, string name, Vector2 at, Vector2 lookAt, string from, string until = null)
        {
            var go = StoryBuilder.Prop(t, art, name, at, lookAt);
            if (go == null) return;
            var actor = go.AddComponent<StoryActor>();
            actor.from = from;
            actor.until = until;
        }

        // ---------- people ----------
        public static void BuildPeople(Terrain t)
        {
            // Traders on the road: only after the settlements talk to each other again.
            Trader(t, "Trader_1", TownA, HessaSpot - Side * 6f + Out * 2f, Gate + Out * 6f + Side * 3f, "ultimatum");
            Trader(t, "Trader_2", TownC, Oasis + new Vector2(-14f, -14f), Oasis + new Vector2(-34f, -30f), "ultimatum");
            Trader(t, "Trader_3", TownD, StoryBuilder.Outpost + new Vector2(-14f, 2f), StoryBuilder.Field + new Vector2(6f, -8f), JobBook.WelcomeId);
            Trader(t, "Trader_4", TownB, Gate + Out * 16f + Side * 6f, Gate + Out * 44f + Side * 3f, JobBook.WelcomeId);

            // Patrols across the roads the war deliveries take.
            Patrol(t, 1, new Vector2(790f, 652f), new Vector2(1180f, 925f), "supply_run");
            Patrol(t, 2, new Vector2(892f, 850f), Oasis, "war_quarry");
            Patrol(t, 3, new Vector2(1062f, 1052f), new Vector2(1250f, 1250f), "war_return");
            Patrol(t, 4, new Vector2(960f, 1030f), StoryBuilder.Outpost, "war_crate");
            Patrol(t, 5, new Vector2(840f, 770f), HessaSpot, "last_south");
            Patrol(t, 6, new Vector2(604f, 914f), StoryBuilder.West, "last_west");
            Patrol(t, 7, new Vector2(690f, 840f), StoryBuilder.Centre, JobBook.FinalId);

            BuildFamilies(t);

            // Both sides rebuild the causeway together.
            Vector2 stone = StoryBuilder.Outpost + new Vector2(-3f, -12f);
            Quiet(t, "Peace_Rebel", StoryBuilder.RebelArt, stone + new Vector2(-3.4f, 1.5f), stone, JobBook.WelcomeId);
            Quiet(t, "Peace_Guard", ArtLookup.CityGuard, stone + new Vector2(3.4f, 1f), stone, JobBook.WelcomeId);
            Quiet(t, "Peace_Helper", TownC, stone + new Vector2(0.5f, 3.6f), stone, JobBook.WelcomeId);
            Quiet(t, "Gate_Porter", TownA, Gate + Out * 11f - Side * 4f, Gate + Out * 9f - Side * 7f, JobBook.WelcomeId);
            Quiet(t, "Gate_Mother", TownD, Gate + Out * 13f - Side * 5f, Gate + Out * 9f - Side * 7f, JobBook.WelcomeId);

            // Only in the ending: the council, and Vael alone with the desert.
            Vector2 table = StoryBuilder.Centre + new Vector2(0f, -3f);
            Person(t, "Film_Victoria", ArtLookup.RebelLeader, table + new Vector2(-2f, 0.6f), table);
            Person(t, "Film_Hessa", ArtLookup.Villager, table + new Vector2(0f, 1.9f), table);
            Person(t, "Film_Lincon", StoryBuilder.ElderArt, table + new Vector2(2f, 0.6f), table);
            Vector2 alone = Gate + Out * 30f - Side * 24f;
            Person(t, "Film_Vael", StoryBuilder.VaelArt, alone, alone + Out * 20f);

            Film(t, 0, table + new Vector2(2.6f, -5.6f), table + new Vector2(0f, 0.6f), 1.7f, 1.05f, new Vector3(-0.16f, 0f, 0.02f));
            Vector2 carts = Gate + Out * 9f - Side * 7f;
            Film(t, 1, carts + Out * 13f + Side * 5f, carts, 2.2f, 1.9f, new Vector3(-Out.x, 0f, -Out.y) * 0.25f);
            Film(t, 2, stone + new Vector2(-6f, 9f), stone, 2.3f, 0.9f, new Vector3(0.2f, 0f, 0f));
            Film(t, 3, alone - Out * 4.6f + Side * 1.4f, alone + Out * 6f, 1.9f, 1.5f, new Vector3(-Out.x, 0.02f, -Out.y) * 0.2f);
            var last = new GameObject("Film_4").AddComponent<FilmMark>();
            last.order = 4;
            last.followSora = true;
            Debug.Log("[DuneTools] STORY WORLD OK");
        }

        // They wait on the far side of an open stretch of sand, 62 m from the quarry gate.
        static void BuildFamilies(Terrain t)
        {
            Vector2 at = StoryBuilder.Waiting_Families, gate = StoryBuilder.Quarry + new Vector2(2f, 4f);
            var mother = StoryBuilder.Waiting(t, "Family_Mother", TownC, "Mother", at, StoryBuilder.Camp, StoryFlow.Stranded, "Families",
                "Is it far?", "war_lantern", StoryFlow.GuideId, "rescue", "regent", "battle", "war_crate");
            var steps = mother.GetComponent<StoryActor>().steps;
            var daughter = StoryBuilder.Person(t, "Family_Daughter", TownD, "", at + new Vector2(-1.8f, 1.6f), StoryBuilder.Camp, steps);
            var father = StoryBuilder.Person(t, "Family_Grandfather", TownB, "", at + new Vector2(1.7f, 1.9f), StoryBuilder.Camp, steps);
            var families = new GameObject("Families").AddComponent<Families>();
            families.people = new[] { mother.transform, daughter.transform, father.transform };
            families.gate = SliceSceneBuilder.OnGround(t, gate.x, gate.y, 0f);
        }

        // Two guards walking across the road. They belong to one object, so the story shows or hides them together.
        static void Patrol(Terrain t, int number, Vector2 at, Vector2 goal, string step)
        {
            var group = new GameObject("Patrol_" + number);
            group.transform.position = SliceSceneBuilder.OnGround(t, at.x, at.y, 0f);
            Vector2 way = (goal - at).normalized, across = new Vector2(-way.y, way.x);
            for (int i = 0; i < 2; i++)
            {
                Vector2 a = at + across * 9f + way * (2.4f * i), b = at - across * 9f + way * (2.4f * i);
                var guard = WorldPlacesBuilder.SpawnNpc(t, ArtLookup.CityGuard, Color.grey, "RoadGuard_" + number + "_" + i, a.x, a.y,
                    StoryBuilder.Yaw(a, b), "Royal Guard", null, false);
                Object.DestroyImmediate(guard.GetComponent<Interactable>());
                Walk(t, guard, a, b, 3f);
                guard.transform.SetParent(group.transform, true);
            }
            group.AddComponent<Patrol>();
            group.AddComponent<StoryActor>().steps = new[] { step };
        }

        static void Trader(Terrain t, string name, string art, Vector2 a, Vector2 b, string from)
        {
            Walk(t, Quiet(t, name, art, a, b, from), a, b, 9f);
        }

        static void Walk(Terrain t, GameObject who, Vector2 a, Vector2 b, float rest)
        {
            var walker = who.AddComponent<Walker>();
            walker.from = SliceSceneBuilder.OnGround(t, a.x, a.y, 0f);
            walker.to = SliceSceneBuilder.OnGround(t, b.x, b.y, 0f);
            walker.rest = rest;
        }

        static GameObject Quiet(Terrain t, string name, string art, Vector2 at, Vector2 lookAt, string from)
        {
            var who = StoryBuilder.Person(t, name, art, "", at, lookAt);
            who.GetComponent<StoryActor>().from = from;
            return who;
        }

        static void Person(Terrain t, string name, string art, Vector2 at, Vector2 lookAt)
        {
            StoryBuilder.Person(t, name, art, "", at, lookAt, JobBook.WelcomeId);
        }

        static void Film(Terrain t, int order, Vector2 at, Vector2 lookAt, float up, float lookUp, Vector3 drift)
        {
            var mark = new GameObject("Film_" + order).AddComponent<FilmMark>();
            mark.order = order;
            mark.drift = drift;
            mark.transform.position = SliceSceneBuilder.OnGround(t, at.x, at.y, up);
            mark.transform.LookAt(SliceSceneBuilder.OnGround(t, lookAt.x, lookAt.y, lookUp));
        }
    }
}

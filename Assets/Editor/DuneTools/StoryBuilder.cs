// T82: the places and people of the war and the last shipment. Who stands where and in which story steps.
// BuildProps runs before the sand is flattened, BuildPeople after every other person exists.
using DuneGlider.Courier;
using DuneGlider.World;
using UnityEditor;
using UnityEngine;

namespace DuneTools
{
    public static class StoryBuilder
    {
        // Optional art: used when the file is there, else a person who is already in the game stands in.
        const string Vael = ArtLookup.Root + "npc_regent_vael/fbx/RegentVael.fbx";
        const string Captain = ArtLookup.Root + "npc_royal_captain/fbx/RoyalCaptain.fbx";
        const string Healer = ArtLookup.Root + "npc_healer/fbx/Healer.fbx";
        const string Elder = ArtLookup.Root + "npc_oasis_elder/fbx/OasisElder.fbx";
        const string TownA = ArtLookup.Root + "npc_town_a/fbx/TownA.fbx", TownB = ArtLookup.Root + "npc_town_b/fbx/TownB.fbx",
            TownC = ArtLookup.Root + "npc_town_c/fbx/TownC.fbx", TownD = ArtLookup.Root + "npc_town_d/fbx/TownD.fbx";
        const string Scout = ArtLookup.Root + "npc_scout/fbx/Scout.fbx";
        const string Ruins = ArtLookup.Root + "env_ruins/fbx/";

        // Where the last families wait: open sand, 62 m from the quarry gate.
        internal static readonly Vector2 Waiting_Families = new Vector2(793f, 1137f);

        internal static readonly Vector2 Camp = new Vector2(1250f, 1250f), Outpost = new Vector2(1180f, 925f),
            Field = new Vector2(1136f, 1022f), Evac = new Vector2(1014f, 1012f), Quarry = new Vector2(733f, 1122f),
            West = new Vector2(474f, 706f), Centre = new Vector2(920f, 981f);

        public static void BuildProps(Terrain terrain)
        {
            Prop(terrain, ArtLookup.RebelTent, "Outpost_Tent", Outpost + new Vector2(9f, 6f), Outpost);
            Prop(terrain, ArtLookup.SupplyPile, "Outpost_Supplies", Outpost + new Vector2(-6f, 6f), Outpost);
            Prop(terrain, ArtLookup.Banner, "Outpost_Banner", Outpost + new Vector2(6f, -5f), Outpost);
            Prop(terrain, ArtLookup.WindScreen, "Outpost_Screen", Outpost + new Vector2(-8f, -3f), Outpost);
            Prop(terrain, ArtLookup.Tent, "Field_Tent", Field + new Vector2(6f, 6f), Field);
            Prop(terrain, Ruins + "RuinDoor.fbx", "Quarry_Gate", Quarry + new Vector2(8f, 9f), Quarry);
            Prop(terrain, ArtLookup.SupplyPile, "Centre_Supplies", Centre + new Vector2(6f, 7f), Centre);
            Prop(terrain, ArtLookup.Banner, "Centre_Banner", Centre + new Vector2(-6f, 7f), Centre);
            StoryWorldBuilder.BuildProps(terrain);     // T84
        }

        internal static GameObject Prop(Terrain terrain, string art, string name, Vector2 at, Vector2 lookAt)
        {
            if (!Art2.Has(art)) return null;
            var go = ArtLookup.Spawn(art, PrimitiveType.Cube, Vector3.one, Color.grey, name);
            SolidArt.Add(go);
            PlacementHelper.PlaceOnTerrain(terrain, go, at.x, at.y, Yaw(at, lookAt));
            return go;
        }

        internal static string VaelArt => Or(Vael, TownB);
        internal static string RebelArt => Or(Scout, TownA);     // T83: one face for the rebel soldier
        internal static string ElderArt => Or(Elder, ArtLookup.FoodSeller);

        public static void BuildPeople(Terrain terrain)
        {
            foreach (var talk in Object.FindObjectsByType<ClientTalk>(FindObjectsSortMode.None)) Named(talk.gameObject, talk.speaker);
            var master = GameObject.Find("GuildMaster");
            if (master != null) Named(master, "Ruggerd");

            // T84: people in the city talk differently once the war is over.
            int villager = 0;
            foreach (var talk in Object.FindObjectsByType<NpcTalk>(FindObjectsSortMode.InstanceID))
            {
                if (talk.speaker == "Gate Guard")
                {
                    talk.lines = ScriptTrust.GuardBefore;
                    talk.afterEnding = ScriptEnd.GuardAfter;
                }
                else if (talk.speaker.Contains("Villager"))
                {
                    if (villager++ == 0) talk.lines = ScriptTrust.VillagersBefore;
                    talk.afterEnding = ScriptEnd.VillagersAfter;
                }
            }

            // The meetings at the rebel camp.
            Person(terrain, "Camp_Hessa", ArtLookup.Villager, "Hessa", Camp + new Vector2(-1.5f, -4.5f), Camp + new Vector2(1f, -1f),
                "council", "ultimatum", "held", "war_lantern", "plan", "last_south");
            Person(terrain, "Camp_Lincon", Or(Elder, ArtLookup.FoodSeller), "Elder Lincon", Camp + new Vector2(3f, -5f), Camp + new Vector2(1f, -1f),
                "council", "ultimatum", "held", "war_lantern", "plan", "last_south");
            Person(terrain, "Camp_Ruggerd", ArtLookup.GuildMaster, "Ruggerd", Camp + new Vector2(6f, -2.5f), Camp + new Vector2(1f, -1f),
                "plan", "last_south");
            Person(terrain, "Camp_Soldier", RebelArt, "Rebel Soldier", Camp + new Vector2(-4.5f, -2f), Camp + new Vector2(1f, -1f),
                "held", "war_lantern");

            // The royal messenger at the outskirts.
            var hessa = GameObject.Find("Hessa");
            if (hessa != null)
            {
                Vector2 h = Flat(hessa.transform.position), ahead = Flat(hessa.transform.forward), side = Flat(hessa.transform.right);
                Vector2 middle = h + ahead * 4f;
                Person(terrain, "Out_Victoria", ArtLookup.RebelLeader, "Victoria", h + side * 3f, middle, "ultimatum");
                Person(terrain, "Out_Lincon", Or(Elder, ArtLookup.FoodSeller), "Elder Lincon", h - side * 3f, middle, "ultimatum");
                Person(terrain, "Out_Messenger", ArtLookup.CityGuard, "Royal Messenger", h + ahead * 8f, h, "ultimatum");
                Person(terrain, "Out_Guard_1", ArtLookup.CityGuard, "", h + ahead * 10f + side * 2.5f, h, "ultimatum");
                Person(terrain, "Out_Guard_2", ArtLookup.CityGuard, "", h + ahead * 10f - side * 2.5f, h, "ultimatum");
            }

            // Victoria beside Ruggerd in the guild room.
            if (master != null)
            {
                Vector3 m = master.transform.position + master.transform.right * 3f + master.transform.forward * 0.6f;
                var v = WorldPlacesBuilder.SpawnNpcAt(ArtLookup.RebelLeader, Color.grey, "Guild_Victoria", m.x, m.y, m.z,
                    master.transform.eulerAngles.y - 25f, "Victoria", null, false);
                Stage(v, "Victoria", "prepare", "supply_run");
            }

            // The causeway: soldiers, the healer behind it, the families on the road.
            Waiting(terrain, "Outpost_Soldier", RebelArt, "Rebel Soldier", Outpost, Outpost + new Vector2(-6f, -8f),
                StoryFlow.Outpost, "Outpost", "Keep moving, Courier. This road is watched.");
            Person(terrain, "Outpost_Victoria", ArtLookup.RebelLeader, "Victoria", Outpost + new Vector2(3f, -1f), Outpost + new Vector2(-6f, -9f),
                "supply_run", "causeway", "war_medic", "war_crate", "won", "plan");
            Person(terrain, "Outpost_Captain", Or(Captain, ArtLookup.CityGuard), "Royal Captain", Outpost + new Vector2(-6f, -12f), Outpost,
                "causeway", "war_medic");
            Person(terrain, "Outpost_Royal_1", ArtLookup.CityGuard, "", Outpost + new Vector2(-9f, -13f), Outpost, "causeway", "war_medic");
            Person(terrain, "Outpost_Royal_2", ArtLookup.CityGuard, "", Outpost + new Vector2(-4f, -15f), Outpost, "causeway", "war_medic");
            Waiting(terrain, "Field_Healer", Or(Healer, TownC), "Healer", Field, Field + new Vector2(-4f, -6f),
                StoryFlow.Field, "Healer", "If you are not bleeding, let me work.");
            Waiting(terrain, "Evac_Hessa", ArtLookup.Villager, "Hessa", Evac, Outpost, StoryFlow.Evac, "Families",
                "Go. We will manage.", "war_medic", "war_message", "war_quarry");
            Person(terrain, "Evac_1", TownC, "", Evac + new Vector2(-2.5f, -2f), Outpost, "war_medic", "war_message", "war_quarry");
            Person(terrain, "Evac_2", TownD, "", Evac + new Vector2(-1f, -4.5f), Outpost, "war_medic", "war_message", "war_quarry");
            Person(terrain, "Evac_3", TownB, "", Evac + new Vector2(-4.5f, -4f), Outpost, "war_medic", "war_message", "war_quarry");

            // The quarry gate, where the Regent arrives.
            Vector2 q = Quarry + new Vector2(5f, -6f);
            Waiting(terrain, "Quarry_Lincon", Or(Elder, ArtLookup.FoodSeller), "Elder Lincon", Quarry, q, StoryFlow.Quarry, "Quarry gate",
                "This gate stays open now.", "war_lantern", StoryFlow.GuideId, "rescue", "regent", "battle", "war_crate", "last_south", "last_quarry", "last_west");
            Person(terrain, "Quarry_Victoria", ArtLookup.RebelLeader, "Victoria", Quarry + new Vector2(4f, 1.5f), q,
                "war_lantern", StoryFlow.GuideId, "rescue", "regent", "battle", "war_crate");
            Person(terrain, "Quarry_Rebel", RebelArt, "Rebel Soldier", Quarry + new Vector2(8f, 0f), q, "war_lantern", StoryFlow.GuideId, "rescue", "regent", "battle", "war_crate");
            Person(terrain, "Quarry_Royal", ArtLookup.CityGuard, "Royal Soldier", Quarry + new Vector2(11f, -5f), Quarry, "war_lantern", StoryFlow.GuideId, "rescue", "regent", "battle", "war_crate");
            Person(terrain, "Quarry_Vael", Or(Vael, TownB), "Regent Vael", q + new Vector2(1f, -5f), Quarry, "regent", "battle", "war_crate");

            // The last shipment.
            Waiting(terrain, "West_Victoria", ArtLookup.RebelLeader, "Victoria", West, West + new Vector2(6f, 4f), StoryFlow.West, "West road",
                "The road is yours, Courier.", "last_south", "last_quarry", "last_west", JobBook.FinalId);
            Vector2 c = Centre + new Vector2(0f, -7f);
            Waiting(terrain, "Centre_Victoria", ArtLookup.RebelLeader, "Victoria", Centre, c, StoryFlow.Centre, "Meeting place", "Hold on.", JobBook.FinalId);
            Person(terrain, "Centre_Lincon", Or(Elder, ArtLookup.FoodSeller), "Elder Lincon", Centre + new Vector2(-3.5f, 0f), c, JobBook.FinalId);
            Person(terrain, "Centre_Rebel", RebelArt, "Rebel Fighter", Centre + new Vector2(4f, -1f), c, JobBook.FinalId);
            Person(terrain, "Centre_Captain", Or(Captain, ArtLookup.CityGuard), "Royal Captain", c + new Vector2(-1f, -4f), Centre, JobBook.FinalId);
            Person(terrain, "Centre_Vael", Or(Vael, TownB), "Regent Vael", c + new Vector2(3f, -4.5f), Centre, JobBook.FinalId);
            Person(terrain, "Centre_Royal", ArtLookup.CityGuard, "", c + new Vector2(-5f, -5f), Centre, JobBook.FinalId);

            // P2: both shout in the battle, so both have to be there.
            Person(terrain, "Quarry_Ruggerd", ArtLookup.GuildMaster, "Ruggerd", Quarry + new Vector2(-4f, 1.5f), q, "battle", "war_crate");
            Person(terrain, "Quarry_Hessa", ArtLookup.Villager, "Hessa", Quarry + new Vector2(-3f, -2.5f), q, "battle", "war_crate");

            StoryWorldBuilder.BuildPeople(terrain);    // T84
            foreach (var p in new[] { Outpost, Field, Quarry, West, Centre, Waiting_Families }) Safe(terrain, p);
            Debug.Log("[DuneTools] STORY OK");
        }

        static string Or(string art, string standIn) => Art2.Has(art) ? art : standIn;
        static Vector2 Flat(Vector3 v) => new Vector2(v.x, v.z);
        internal static float Yaw(Vector2 from, Vector2 to) => Mathf.Atan2(to.x - from.x, to.y - from.y) * Mathf.Rad2Deg;

        static void Named(GameObject go, string speaker)
        {
            if (go.GetComponent<StoryActor>() == null) go.AddComponent<StoryActor>().speaker = speaker;
        }

        static void Stage(GameObject go, string speaker, params string[] steps)
        {
            var actor = go.AddComponent<StoryActor>();
            actor.speaker = speaker;
            actor.steps = steps;
        }

        // Only part of a scene: nothing to press.
        internal static GameObject Person(Terrain terrain, string name, string art, string speaker, Vector2 at, Vector2 lookAt, params string[] steps)
        {
            var npc = WorldPlacesBuilder.SpawnNpc(terrain, art, Color.grey, name, at.x, at.y, Yaw(at, lookAt), speaker, null, false);
            Object.DestroyImmediate(npc.GetComponent<Interactable>());
            Stage(npc, speaker, steps);
            return npc;
        }

        // Takes a story delivery.
        internal static GameObject Waiting(Terrain terrain, string name, string art, string speaker, Vector2 at, Vector2 lookAt, string id,
            string label, string idle, params string[] steps)
        {
            var npc = WorldPlacesBuilder.SpawnNpc(terrain, art, Color.grey, name, at.x, at.y, Yaw(at, lookAt), speaker, null, false);
            var talk = npc.AddComponent<ClientTalk>();
            talk.id = id;
            talk.speaker = speaker;
            talk.strangerLines = talk.idleLines = new[] { idle };
            var place = npc.AddComponent<MapPlace>();
            place.label = label;
            place.targetId = id;
            Stage(npc, speaker, steps);
            return npc;
        }

        // Stone under the sand: the worm cannot take you while people talk.
        static void Safe(Terrain terrain, Vector2 at)
        {
            var go = new GameObject("SafeZone_Story");
            go.transform.position = SliceSceneBuilder.OnGround(terrain, at.x, at.y, 0f);
            var box = go.AddComponent<BoxCollider>();
            box.isTrigger = true;
            box.size = new Vector3(30f, 30f, 30f);
            go.AddComponent<SafeZone>();
        }
    }
}

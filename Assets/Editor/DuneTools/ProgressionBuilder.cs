// T66-T71: adds the rest of the game to the slice scene: two new clients, shops, beds, the camp kit,
// map places, saving and night cold. Runs after the world and the player exist.
using DuneGlider.Courier;
using DuneGlider.Player;
using DuneGlider.Survival;
using DuneGlider.UI;
using DuneGlider.World;
using UnityEditor;
using UnityEngine;

namespace DuneTools
{
    public static class ProgressionBuilder
    {
        const string CampArt = ArtLookup.Root + "env_campkit/fbx/";   // T87
        const string ElderArt = ArtLookup.Root + "npc_oasis_elder/fbx/OasisElder.fbx";   // Duet phase 8.3

        public static void Build(Terrain terrain, GameObject player)
        {
            BuildClients(terrain);
            BuildShops();
            BuildBeds(terrain);
            BuildPlaces(terrain);
            StoryBuilder.BuildPeople(terrain);   // T82

            player.AddComponent<CampKit>().template = BuildCampTemplate();
            WornArt.Attach(player);              // T88
            player.AddComponent<GearEffects>();
            player.AddComponent<NightCold>();
            player.AddComponent<MapScreen>();
            player.AddComponent<TargetMarker>();
            player.AddComponent<SaveKeeper>();
            player.AddComponent<StoryTeller>();   // T82
            Debug.Log("[DuneTools] PROGRESSION OK");
        }

        static void BuildClients(Terrain terrain)
        {
            var leader = Find("RebelLeader");
            if (leader != null)
            {
                var talk = leader.AddComponent<ClientTalk>();
                talk.id = JobBook.Rebel;
                talk.speaker = "Victoria";
                leader.GetComponent<Interactable>().prompt = "Talk to Victoria";
                talk.idleLines = new[] { "Rest by the fire, Courier.", "When there is work, I will tell you." };
                Mark(leader, "Rebel camp", JobBook.Rebel);
            }

            Vector2 oasis = DesertTerrainBuilder.Oasis;
            var elderSpot = oasis + new Vector2(-4.4f, -12.2f);
            var elder = Client(terrain, Art2.Has(ElderArt) ? ElderArt : ArtLookup.FoodSeller, "OasisElder", elderSpot,
                Yaw(oasis, elderSpot), "Elder Lincon", JobBook.Elder,
                new[] { "The water is free. It always was.", "Sit. Drink. The desert is in no hurry." },
                new[] { "The water remembers you, Courier.", "Go well. Walk softly." });
            Mark(elder, "Oasis", JobBook.Elder);
            // T78: his staff stands in the sand at his right hand (it uses the city's wood texture).
            const string staffArt = ArtLookup.Root + "env_city/fbx/OasisElderStaff.fbx";
            if (Art2.Has(staffArt))
            {
                Vector3 hand = elder.transform.position + elder.transform.right * 0.5f + elder.transform.forward * 0.15f;
                var staff = ArtLookup.Spawn(staffArt, PrimitiveType.Cylinder, Vector3.one, Color.grey, "OasisElderStaff");
                PlacementHelper.PlaceOnTerrain(terrain, staff, hand.x, hand.z, 0f);
            }

            // Hessa waits beside the road, just outside the city gate.
            Vector2 spot = CityLayout.Center + CityLayout.Outward * 98f + CityLayout.SideDir * 14f;
            Vector2 road = CityLayout.Center + CityLayout.Outward * 98f;
            var hessa = Client(terrain, ArtLookup.Villager, "Hessa", spot, Yaw(road, spot), "Hessa", JobBook.Hessa,
                new[] { "They do not let us sleep inside the walls.", "If you ever have work with the guild, remember us." },
                new[] { "My boy asks about your board every day.", "Mind the ground out there." });
            Mark(hessa, "Hessa", JobBook.Hessa).labelDown = -9f;
        }

        static GameObject Client(Terrain terrain, string art, string name, Vector2 at, float yaw, string speaker,
            string id, string[] stranger, string[] idle)
        {
            var npc = WorldPlacesBuilder.SpawnNpc(terrain, art, new Color(0.45f, 0.5f, 0.6f), name, at.x, at.y, yaw,
                speaker, null, false);
            var talk = npc.AddComponent<ClientTalk>();
            talk.id = id;
            talk.speaker = speaker;
            talk.strangerLines = stranger;
            talk.idleLines = idle;
            return npc;
        }

        static float Yaw(Vector2 to, Vector2 from) => Mathf.Atan2(to.x - from.x, to.y - from.y) * Mathf.Rad2Deg;

        static void BuildShops()
        {
            Shop("GearSeller", ItemBook.Gear);
            Shop("GearSeller_2", ItemBook.Straps);
            Shop("FoodSeller", ItemBook.Drinks);
            Shop("FoodSeller_2", ItemBook.Food);
        }

        static void Shop(string npcName, string shop)
        {
            var npc = Find(npcName);
            if (npc == null) return;
            var keeper = npc.AddComponent<ShopKeeper>();
            keeper.shop = shop;
            var old = npc.GetComponent<NpcTalk>();
            if (old != null)
            {
                keeper.speaker = old.speaker;
                keeper.chat = old.lines;
                Object.DestroyImmediate(old);
            }
            npc.GetComponent<Interactable>().prompt = "Trade with " + keeper.speaker;
        }

        static void BuildBeds(Terrain terrain)
        {
            // In front of Sora's door (the dome's door side looks towards the city).
            Vector2 home = new Vector2(420f, 260f);
            Vector2 door = home + (CityLayout.Center - home).normalized * 5.6f;
            if (!HomeRoomBuilder.Build(terrain, home, door))    // T86: the bed stands inside when the room exists
            {
                var bed = new GameObject("HomeBed");
                bed.transform.position = SliceSceneBuilder.OnGround(terrain, door.x, door.y, 1f);
                Bed(bed, "Home", 3f, true);
            }
            foreach (var name in new[] { "CheckpointTent_A", "CheckpointTent_B" })
            {
                var tent = Find(name);
                if (tent != null) Bed(tent, "Checkpoint tent", 5f, false);
            }
        }

        internal static void Bed(GameObject go, string title, float range, bool home)
        {
            var use = go.GetComponent<Interactable>();
            if (use == null) use = go.AddComponent<Interactable>();
            use.prompt = "Rest";
            use.range = range;
            var rest = go.AddComponent<RestSpot>();
            rest.title = title;
            rest.isHome = home;
        }

        // A hidden tent that CampKit copies when the player pitches it. Its height above zero is kept.
        static GameObject BuildCampTemplate()
        {
            string model = Art2.Has(CampArt + "TentSmall.fbx") ? CampArt + "TentSmall.fbx" : ArtLookup.Tent;    // T87
            bool art = AssetDatabase.LoadAssetAtPath<GameObject>(model) != null;
            var tent = ArtLookup.Spawn(model, PrimitiveType.Cube, new Vector3(4.7f, 2f, 4.9f),
                new Color(0.85f, 0.5f, 0.25f), "CampTemplate");
            tent.transform.position = Vector3.zero;
            float low = PlacementHelper.WorldBounds(tent).min.y;
            tent.transform.position = Vector3.up * (art ? -low - 0.05f : -low);

            var point = new GameObject("CheckpointPoint");
            point.transform.SetParent(tent.transform, true);
            point.transform.position = tent.transform.forward * 4f + Vector3.up * 1.1f;
            tent.AddComponent<CheckpointTent>().point = point.transform;
            Bed(tent, "Your camp", 5f, false);
            tent.AddComponent<MapPlace>().label = "Your camp";

            if (model != ArtLookup.Tent) BuildCampSite(tent);

            var zone = new GameObject("CampShelter");
            zone.transform.SetParent(tent.transform, true);
            zone.transform.position = Vector3.zero;
            zone.transform.rotation = Quaternion.identity;
            var box = zone.AddComponent<BoxCollider>();
            box.isTrigger = true;
            box.size = new Vector3(12f, 20f, 12f);
            zone.AddComponent<SafeZone>();
            tent.SetActive(false);
            return tent;
        }

        // T87: bed inside the tent, pot over a small fire and a stool in front. CampKit sets each on the sand.
        static void BuildCampSite(GameObject tent)
        {
            CampThing(tent, "BedrollOpen.fbx", "Bed", new Vector3(0f, 0.02f, 0f), 180f);
            var pot = CampThing(tent, "CookPot.fbx", "Pot", new Vector3(1.1f, 0f, 2.7f), 25f);
            CampThing(tent, "CampStool.fbx", "Stool", new Vector3(-0.35f, 0f, 3.1f), 70f);
            if (pot == null) return;
            var fire = new GameObject("CampFire");
            fire.transform.SetParent(pot.transform, true);
            fire.transform.position = pot.transform.position + Vector3.up * 0.1f;
            fire.AddComponent<FireGlow>().flame = SliceSceneBuilder.Flame("TentFlame");
        }

        static GameObject CampThing(GameObject tent, string file, string name, Vector3 at, float yaw)
        {
            var go = Art2.TrySpawn(CampArt + file, CampKit.LooseThing + name, null);
            if (go == null) return null;
            go.transform.rotation = Quaternion.Euler(0f, yaw, 0f) * go.transform.rotation;
            go.transform.position = at;
            go.transform.SetParent(tent.transform, true);
            return go;
        }

        static void BuildPlaces(Terrain terrain)
        {
            Vector2 door = CityLayout.GuildDoorPosition;
            Place(terrain, "City", JobBook.Guild, door.x, door.y).labelLeft = true;
            Place(terrain, "Home", "", 420f, 260f).labelDown = 7f;
            Place(terrain, "Tent", "", 650f, 650f);
            Place(terrain, "Tent", "", 1000f, 1000f);
        }

        static MapPlace Place(Terrain terrain, string label, string id, float x, float z)
        {
            var go = new GameObject("MapPlace_" + label);
            go.transform.position = SliceSceneBuilder.OnGround(terrain, x, z, 0f);
            return Mark(go, label, id);
        }

        static MapPlace Mark(GameObject go, string label, string id)
        {
            var place = go.AddComponent<MapPlace>();
            place.label = label;
            place.targetId = id;
            return place;
        }

        static GameObject Find(string name)
        {
            var go = GameObject.Find(name);
            if (go == null) Debug.LogWarning("[DuneTools] progression: not found in the scene: " + name);
            return go;
        }
    }
}

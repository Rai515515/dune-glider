// Places the Slice 1 world from GAME_PLAN.md: city, home, tents, rebel camp, NPCs and safe zones.
using DuneGlider.Animation;
using DuneGlider.World;
using UnityEditor;
using UnityEngine;

namespace DuneTools
{
    public static class WorldPlacesBuilder
    {
        public static void Build(Terrain terrain)
        {
            PlacementHelper.Begin();
            CityBuilder.Build(terrain);
            BuildHome(terrain);
            var tentA = BuildCheckpoint(terrain, "CheckpointTent_A", 650f, 650f);
            var tentB = BuildCheckpoint(terrain, "CheckpointTent_B", 1000f, 1000f);
            BuildRebelCamp(terrain);
            SurroundingsBuilder.Build(terrain);
            DesertLifeBuilder.BuildLandmarks(terrain); // T76
            // T43: flatten all placed footprints together, then ground them; later pieces sample real ground.
            PlacementHelper.FlattenAndGround(terrain);
            OasisPool.Dig(terrain); // T73
            CityBuilder.BuildNpcs(terrain);
            BuildNpcs(terrain);
            BuildGuildRoom(terrain);
            BuildSafeZones(terrain, tentA, tentB);
            Debug.Log("[DuneTools] WORLD PLACES OK");
        }

        static bool HasArt(string path) => AssetDatabase.LoadAssetAtPath<GameObject>(path) != null;
        static float Ground(Terrain terrain, float x, float z) => PlacementHelper.Ground(terrain, x, z);
        static float YawTo(float fromX, float fromZ, float toX, float toZ) =>
            Mathf.Atan2(toX - fromX, toZ - fromZ) * Mathf.Rad2Deg;
        static GameObject Place(Terrain terrain, string path, Vector3 fallbackBox, Color colour, string name,
            float x, float z, float yaw, float foot)
        {
            bool art = AssetDatabase.LoadAssetAtPath<GameObject>(path) != null;
            var go = ArtLookup.Spawn(path, PrimitiveType.Cube, fallbackBox, colour, name);
            if (art) go.transform.localScale = Vector3.one;
            return PlacementHelper.PlaceOnTerrain(terrain, go, x, z, yaw);
        }
        static void BuildHome(Terrain terrain)
        {
            float yaw = YawTo(420f, 260f, CityLayout.CenterX, CityLayout.CenterZ);
            Place(terrain, ArtLookup.HomeDome, new Vector3(6f, 3.7f, 7.4f),
                new Color(0.72f, 0.58f, 0.42f), "HomeDome", 420f, 260f, yaw, 8f).AddSolid();
            Place(terrain, ArtLookup.BoardRack, new Vector3(7.2f, 2.4f, 5.1f),
                new Color(0.6f, 0.45f, 0.3f), "HomeYard", 420f, 260f, yaw, 8f);
        }
        static GameObject BuildCheckpoint(Terrain terrain, string name, float x, float z)
        {
            var tent = Place(terrain, ArtLookup.Tent, new Vector3(4.7f, 4f, 4.9f),
                new Color(0.85f, 0.5f, 0.25f), name, x, z, YawTo(x, z, CityLayout.CenterX, CityLayout.CenterZ), 3f);
            var point = new GameObject("CheckpointPoint");
            point.transform.SetParent(tent.transform, false);
            point.transform.localPosition = new Vector3(0f, 1f, 4.2f); // T73: in front of the tent, not inside it
            var marker = tent.AddComponent<CheckpointTent>();
            marker.point = point.transform;
            return tent;
        }

        static void BuildRebelCamp(Terrain terrain)
        {
            float cx = 1250f, cz = 1250f;
            Place(terrain, ArtLookup.RebelTent, new Vector3(8.6f, 2.1f, 6.8f),
                new Color(0.65f, 0.4f, 0.3f), "RebelTent_1", 1256f, 1246f, YawTo(1256f, 1246f, cx, cz), 5f);
            Place(terrain, ArtLookup.RebelTent, new Vector3(8.6f, 2.1f, 6.8f),
                new Color(0.65f, 0.4f, 0.3f), "RebelTent_2", 1243f, 1254f, YawTo(1243f, 1254f, cx, cz), 5f);
            Place(terrain, ArtLookup.Campfire, new Vector3(3.4f, 1.3f, 3.8f),
                new Color(0.5f, 0.35f, 0.2f), "Campfire", 1249f, 1250f, 0f, 2f);
            Place(terrain, ArtLookup.Banner, new Vector3(3.2f, 5.2f, 2.9f),
                new Color(0.75f, 0.25f, 0.18f), "Banner", 1256f, 1256f, 135f, 2f);
            Place(terrain, ArtLookup.SupplyPile, new Vector3(3.5f, 2f, 3.5f),
                new Color(0.6f, 0.45f, 0.3f), "SupplyPile", 1244f, 1245f, 0f, 2f);
            Place(terrain, ArtLookup.WindScreen, new Vector3(5f, 1.8f, 1f),
                new Color(0.65f, 0.4f, 0.3f), "WindScreen_1", 1262f, 1248f, 90f, 3f);
            Place(terrain, ArtLookup.WindScreen, new Vector3(5f, 1.8f, 1f),
                new Color(0.65f, 0.4f, 0.3f), "WindScreen_2", 1238f, 1254f, 90f, 3f);
        }

        static void BuildNpcs(Terrain terrain)
        {
            // Rebel Leader: takes the cargo if the Courier carries it, pays out and ends Act 1.
            var leader = SpawnNpc(terrain, ArtLookup.RebelLeader, new Color(0.7f, 0.3f, 0.3f), "RebelLeader", 1252f, 1250f,
                YawTo(1252f, 1250f, 1150f, 1150f), "Rebel Leader", null, false);
            var leaderTalk = leader.AddComponent<RebelLeaderTalk>();
            leaderTalk.cargoLines = new[]
            {
                "So the guild sent the Powder of Petals.",
                "Good timing, Courier. The camp can breathe again.",
                "Take your pay. The desert is yours now."
            };
            leaderTalk.emptyLines = new[]
            {
                "Come back when you have something for me."
            };
        }

        internal static GameObject SpawnNpc(Terrain terrain, string path, Color colour, string name, float x, float z,
            float yaw, string speaker, string[] lines, bool talk)
        {
            return SpawnNpcAt(path, colour, name, x, Ground(terrain, x, z), z, yaw, speaker, lines, talk);
        }

        static GameObject SpawnNpcAt(string path, Color colour, string name, float x, float groundY, float z,
            float yaw, string speaker, string[] lines, bool talk)
        {
            bool art = HasArt(path);
            var npc = ArtLookup.Spawn(path, PrimitiveType.Capsule, Vector3.one, colour, name);
            npc.transform.position = new Vector3(x, groundY + (art ? 0f : 1f) + 0.03f, z);
            npc.transform.rotation = Quaternion.Euler(0f, yaw, 0f);

            // T42: real body animation (generated controllers: guards get their own idle).
            bool guard = name.StartsWith("CityGuard");
            var npcAnimator = npc.AddComponent<NpcAnimator>();
            npcAnimator.speaker = speaker;
            npcAnimator.isGuard = guard;
            var animator = npc.GetComponentInChildren<Animator>(true);
            if (animator != null)
            {
                string ctrlPath = guard ? AnimationBuilder.GuardControllerPath : AnimationBuilder.NpcControllerPath;
                var ctrl = AssetDatabase.LoadAssetAtPath<RuntimeAnimatorController>(ctrlPath);
                if (ctrl != null)
                {
                    animator.runtimeAnimatorController = ctrl;
                    animator.applyRootMotion = false;
                }
                else Debug.LogWarning("[DuneTools] NPC controller missing for " + name + ": " + ctrlPath);
                npcAnimator.animator = animator;
            }
            else Debug.LogWarning("[DuneTools] NPC " + name + " has no Animator component");

            var interact = npc.AddComponent<Interactable>();
            interact.prompt = "Talk to " + speaker;
            interact.range = 3f;
            if (talk)
            {
                var npcTalk = npc.AddComponent<NpcTalk>();
                npcTalk.speaker = speaker;
                npcTalk.lines = lines;
            }
            return npc;
        }

        // T32: a 30 m room under the guild hall with the Guild Master and two stair teleporters.
        static void BuildGuildRoom(Terrain terrain)
        {
            Vector2 guild = CityLayout.GuildPosition;
            Vector2 door = CityLayout.GuildDoorPosition;
            float gx = guild.x, gz = guild.y;
            float ground = Ground(terrain, gx, gz);
            float doorGround = Ground(terrain, door.x, door.y);
            float floorY = ground - 30f;         // top surface of the room floor
            const float width = 30f;             // inner size
            const float height = 6f;
            const float thick = 0.5f;

            string folder = DesertTerrainBuilder.Folder;
            var floorMat = SceneCommon.Lit(folder, "GuildFloor", new Color(0.48f, 0.37f, 0.27f));
            var wallMat = SceneCommon.Lit(folder, "GuildWall", new Color(0.58f, 0.45f, 0.33f));

            var room = new GameObject("GuildRoom");
            room.transform.position = new Vector3(gx, floorY, gz);
            room.AddComponent<GuildRoomAtmosphere>();

            var floor = SceneCommon.Shape(PrimitiveType.Cube, "GuildFloor", floorMat, true);
            floor.transform.SetParent(room.transform, false);
            floor.transform.localScale = new Vector3(width + 2f * thick, thick, width + 2f * thick);
            floor.transform.localPosition = new Vector3(0f, -thick * 0.5f, 0f);

            var ceiling = SceneCommon.Shape(PrimitiveType.Cube, "GuildCeiling", wallMat, true);
            ceiling.transform.SetParent(room.transform, false);
            ceiling.transform.localScale = new Vector3(width + 2f * thick, thick, width + 2f * thick);
            ceiling.transform.localPosition = new Vector3(0f, height + thick * 0.5f, 0f);

            float wallSpan = width + 2f * thick;
            float wallOffset = width * 0.5f + thick * 0.5f;
            MakeRoomWall(room.transform, "GuildWall_N", wallMat, new Vector3(0f, height * 0.5f, wallOffset),
                new Vector3(wallSpan, height, thick));
            MakeRoomWall(room.transform, "GuildWall_S", wallMat, new Vector3(0f, height * 0.5f, -wallOffset),
                new Vector3(wallSpan, height, thick));
            MakeRoomWall(room.transform, "GuildWall_E", wallMat, new Vector3(wallOffset, height * 0.5f, 0f),
                new Vector3(thick, height, wallSpan));
            MakeRoomWall(room.transform, "GuildWall_W", wallMat, new Vector3(-wallOffset, height * 0.5f, 0f),
                new Vector3(thick, height, wallSpan));

            Vector3[] lampSpots = { new Vector3(-5f, height - 1.2f, 8.5f), new Vector3(5f, height - 1.2f, 8.5f),
                                    new Vector3(-6f, height - 1.2f, -3f), new Vector3(6f, height - 1.2f, -3f) };
            for (int i = 0; i < lampSpots.Length; i++)
            {
                var lampGo = new GameObject("GuildLamp_" + (i + 1));
                lampGo.transform.SetParent(room.transform, false);
                lampGo.transform.localPosition = lampSpots[i];
                var lamp = lampGo.AddComponent<Light>();
                lamp.type = LightType.Point;
                lamp.color = new Color(1f, 0.75f, 0.45f);
                lamp.intensity = 9f;
                lamp.range = 28f;
            }

            PlaceRoomProp(room.transform, ArtLookup.SupplyPile, new Vector3(3.5f, 2f, 3.5f),
                new Color(0.6f, 0.45f, 0.3f), "GuildCrates_1", new Vector3(-9.5f, 0f, 4.5f), 25f);
            PlaceRoomProp(room.transform, ArtLookup.SupplyPile, new Vector3(3.5f, 2f, 3.5f),
                new Color(0.6f, 0.45f, 0.3f), "GuildCrates_2", new Vector3(10f, 0f, 3f), -35f);
            PlaceRoomProp(room.transform, ArtLookup.Banner, new Vector3(3.2f, 5.2f, 2.9f),
                new Color(0.75f, 0.25f, 0.18f), "GuildBanner_1", new Vector3(-12.5f, 0f, 9.5f), 80f);
            PlaceRoomProp(room.transform, ArtLookup.Banner, new Vector3(3.2f, 5.2f, 2.9f),
                new Color(0.75f, 0.25f, 0.18f), "GuildBanner_2", new Vector3(12.5f, 0f, 9.5f), -80f);
            PlaceRoomProp(room.transform, ArtLookup.Campfire, new Vector3(3.4f, 1.3f, 3.8f),
                new Color(0.5f, 0.35f, 0.2f), "GuildCampfire", new Vector3(7.5f, 0f, -4.5f), 0f);

            // Guild Master inside, facing the arrival point; gives the Act 1 job after talking.
            var master = SpawnNpcAt(ArtLookup.GuildMaster, new Color(0.55f, 0.42f, 0.3f), "GuildMaster",
                gx, floorY, gz + 8f, 0f, "Guild Master", new[]
                {
                    "Welcome to the guild, Courier.",
                    "An urgent parcel: Powder of Petals for the Rebel Leader at the eastern camp.",
                    "Have it in her hands by 20:00. Late work pays half."
                }, true);
            master.AddComponent<GuildJobGiver>();
            master.GetComponent<Interactable>().range = 4.5f; // the prompt shows on arrival

            // Arrival point inside the room (player capsule middle is 1 m above the floor).
            var roomArrival = new GameObject("GuildRoomArrival");
            roomArrival.transform.SetParent(room.transform, false);
            roomArrival.transform.localPosition = new Vector3(0f, 1.1f, 11.2f);
            roomArrival.transform.localRotation = Quaternion.Euler(0f, 180f, 0f); // facing the Guild Master
            // Return-up marker on the square just in front of the guild hall entrance.
            var upMarker = new GameObject("GuildStairUpPoint");
            upMarker.transform.position = new Vector3(door.x, doorGround + 1.1f, door.y);
            upMarker.transform.rotation = Quaternion.Euler(0f, CityLayout.GuildYaw, 0f);

            // Stair down at the guild hall (in the city), stair up inside the room.
            var stairMat = SceneCommon.Lit(folder, "GuildStair", new Color(0.4f, 0.3f, 0.2f));
            var downGo = SceneCommon.Shape(PrimitiveType.Cube, "GuildStairDown", stairMat, false);
            downGo.transform.position = new Vector3(door.x, doorGround + 0.9f, door.y);
            downGo.transform.localScale = new Vector3(2.6f, 1.8f, 1.2f);
            var downInteract = downGo.AddComponent<Interactable>();
            downInteract.prompt = "Go down";
            downInteract.range = 3.5f;
            var downTele = downGo.AddComponent<Teleporter>();
            downTele.target = roomArrival.transform;

            var upGo = SceneCommon.Shape(PrimitiveType.Cube, "GuildStairUp", stairMat, false);
            upGo.transform.SetParent(room.transform, false);
            upGo.transform.localPosition = new Vector3(0f, 1.3f, 14f);
            upGo.transform.localScale = new Vector3(2.6f, 2f, 1f);
            var upInteract = upGo.AddComponent<Interactable>();
            upInteract.prompt = "Go up";
            upInteract.range = 2.2f;
            var upTele = upGo.AddComponent<Teleporter>();
            upTele.target = upMarker.transform;
            GuildArt.Apply(room.transform, downGo, upGo, lampSpots, height);
        }

        static void MakeRoomWall(Transform parent, string name, Material material, Vector3 pos, Vector3 scale)
        {
            var wall = SceneCommon.Shape(PrimitiveType.Cube, name, material, true);
            wall.transform.SetParent(parent, false);
            wall.transform.localPosition = pos;
            wall.transform.localScale = scale;
        }

        static void PlaceRoomProp(Transform room, string path, Vector3 fallbackSize, Color colour, string name,
            Vector3 localPos, float yaw)
        {
            var go = ArtLookup.Spawn(path, PrimitiveType.Cube, fallbackSize, colour, name);
            go.transform.SetParent(room, false);
            Quaternion orig = go.transform.localRotation;
            go.transform.localRotation = Quaternion.Euler(0f, yaw, 0f) * orig;
            go.transform.localPosition = localPos;
            Bounds b = PlacementHelper.WorldBounds(go);
            go.transform.position += Vector3.up * (room.position.y - b.min.y);
            Debug.Log("[DuneTools] room prop " + name + " bottom=" + PlacementHelper.WorldBounds(go).min.y.ToString("0.000") +
                      " floor=" + room.position.y.ToString("0.000") + " up=" + go.transform.up.ToString("0.00"));
        }

        static void BuildSafeZones(Terrain terrain, GameObject tentA, GameObject tentB)
        {
            MakeSafeZone(terrain, "City", CityLayout.CenterX, CityLayout.CenterZ, 190f, 190f);
            MakeSafeZone(terrain, "Home", 420f, 260f, 36f, 36f);
            MakeSafeZone(terrain, "CheckpointA", tentA.transform.position.x, tentA.transform.position.z, 20f, 20f);
            MakeSafeZone(terrain, "CheckpointB", tentB.transform.position.x, tentB.transform.position.z, 20f, 20f);
            MakeSafeZone(terrain, "RebelCamp", 1250f, 1250f, 60f, 60f);
            // T66: the oasis is a delivery place in the middle of worm ground, so its wet soil is safe.
            MakeSafeZone(terrain, "Oasis", DesertTerrainBuilder.Oasis.x, DesertTerrainBuilder.Oasis.y, 38f, 38f);
            // T46: safe rock cluster just outside the worm territory edge (~232 m from 850,850).
            MakeSafeZone(terrain, "RockEdge", 686f, 686f, 26f, 26f);
        }

        static void MakeSafeZone(Terrain terrain, string name, float x, float z, float sizeX, float sizeZ)
        {
            float ground = Ground(terrain, x, z);
            var go = new GameObject("SafeZone_" + name);
            go.transform.position = new Vector3(x, ground + 20f, z);
            var box = go.AddComponent<BoxCollider>();
            box.isTrigger = true;
            box.size = new Vector3(sizeX, 120f, sizeZ);
            go.AddComponent<SafeZone>();
        }
    }
}

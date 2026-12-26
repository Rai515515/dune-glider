// T86: the inside of Sora's home. A room under the dome, entered through the door; the bed stands in it.
// Without Duet's HomeInterior.fbx nothing is built and the bed stays outside the door.
using DuneGlider.World;
using UnityEngine;

namespace DuneTools
{
    public static class HomeRoomBuilder
    {
        const string Model = ArtLookup.Root + "env_home/fbx/HomeInterior.fbx";
        const float Depth = 30f;     // m under the sand

        public static bool Build(Terrain terrain, Vector2 home, Vector2 door)
        {
            if (!Art2.Has(Model)) return false;
            var room = new GameObject("HomeRoom");
            room.transform.position = SliceSceneBuilder.OnGround(terrain, home.x, home.y, -Depth);
            var air = room.AddComponent<GuildRoomAtmosphere>();
            air.centerLocal = new Vector3(0f, 1.5f, 0f);
            air.halfExtents = new Vector3(3.2f, 2.4f, 3.2f);

            // The door side of the model is +Z here.
            SolidArt.Add(Art2.TrySpawn(Model, "HomeInterior", room.transform));
            var wood = SceneCommon.Lit(DesertTerrainBuilder.Folder, "HomeDoorWood", new Color(0.33f, 0.21f, 0.12f));
            Box(room.transform, "HomeDoorInside", wood, new Vector3(0f, 0.93f, 2.76f), new Vector3(1.2f, 1.95f, 0.08f));
            Box(room.transform, "HomeFloorUnder", null, new Vector3(0f, -0.3f, 0f), new Vector3(7f, 0.5f, 7f));
            Lamp(room.transform, "HomeLamp", new Vector3(0f, 2.3f, 0f), new Color(1f, 0.80f, 0.56f), 4f, 8f);
            Lamp(room.transform, "HomeStoveGlow", new Vector3(1.5f, 0.7f, -1.1f), new Color(1f, 0.52f, 0.22f), 1.2f, 4f);

            Vector2 city = CityLayout.Center - home;
            float outward = Mathf.Atan2(city.x, city.y) * Mathf.Rad2Deg;
            var arrive = Point("HomeArrival", room.transform.position + new Vector3(0f, 1.1f, 1.5f), 180f);
            Vector2 step = door + city.normalized * 0.8f;
            var leave = Point("HomeOutPoint", SliceSceneBuilder.OnGround(terrain, step.x, step.y, 1.1f), outward);

            Way("HomeDoor", SliceSceneBuilder.OnGround(terrain, door.x, door.y, 1f), "Go inside", 3f, arrive);
            Way("HomeWayOut", room.transform.position + new Vector3(0f, 1.1f, 2.5f), "Go outside", 1.4f, leave);

            var bed = new GameObject("HomeBed");
            bed.transform.SetParent(room.transform, false);
            bed.transform.localPosition = new Vector3(-1.3f, 0.9f, -0.7f);
            ProgressionBuilder.Bed(bed, "Home", 1.7f, true);
            Debug.Log("[DuneTools] HOME ROOM OK");
            return true;
        }

        static void Way(string name, Vector3 at, string prompt, float range, Transform target)
        {
            var go = new GameObject(name);
            go.transform.position = at;
            var use = go.AddComponent<Interactable>();
            use.prompt = prompt;
            use.range = range;
            go.AddComponent<Teleporter>().target = target;
        }

        static Transform Point(string name, Vector3 at, float yaw)
        {
            var go = new GameObject(name);
            go.transform.SetPositionAndRotation(at, Quaternion.Euler(0f, yaw, 0f));
            return go.transform;
        }

        // Solid. No material = invisible.
        static void Box(Transform room, string name, Material look, Vector3 at, Vector3 size)
        {
            var go = SceneCommon.Shape(PrimitiveType.Cube, name, look, true);
            if (look == null) Object.DestroyImmediate(go.GetComponent<MeshRenderer>());
            go.transform.SetParent(room, false);
            go.transform.localPosition = at;
            go.transform.localScale = size;
        }

        static void Lamp(Transform room, string name, Vector3 at, Color colour, float strength, float range)
        {
            var lamp = new GameObject(name).AddComponent<Light>();
            lamp.transform.SetParent(room, false);
            lamp.transform.localPosition = at;
            lamp.type = LightType.Point;
            lamp.color = colour;
            lamp.intensity = strength;
            lamp.range = range;
            lamp.shadows = LightShadows.None;
        }
    }
}

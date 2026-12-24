// T54: dresses the underground guild room with the new guild models when their files exist.
// The old box walls, stair triggers and teleporters stay for collision; only their look is hidden.
using UnityEngine;

namespace DuneTools
{
    public static class GuildArt
    {
        public static void Apply(Transform room, GameObject stairDown, GameObject stairUp, Vector3[] lampSpots, float height)
        {
            var model = Art2.TrySpawn(Art2.Guild + "GuildRoom.fbx", "GuildRoomModel", room);
            if (model != null) SolidArt.Add(model);   // T76: pillars and ledge are solid
            if (model != null) WallLamps(room);
            if (model != null)
                foreach (var name in new[] { "GuildFloor", "GuildCeiling", "GuildWall_N", "GuildWall_S", "GuildWall_E", "GuildWall_W" })
                    HideLook(room.Find(name));
            else GuildDressing.Build(room, lampSpots, height); // T63

            // Stair up: its foot stands in the doorway in the middle of the +Z wall.
            var up = Art2.TrySpawn(Art2.Guild + "GuildStair.fbx", "GuildStairModel", room);
            if (up != null) Put(up, new Vector3(0f, 0f, 15.8f), 180f);
            else GuildSteps.Steps(room);
            HideLook(stairUp.transform);

            // Hatch in the street: on the ground at the old marker, facing the same way.
            var hatch = Art2.TrySpawn(Art2.Guild + "GuildHatch.fbx", "GuildHatchModel", null);
            if (hatch != null)
            {
                hatch.transform.position = stairDown.transform.position + Vector3.down * 0.9f;
                hatch.transform.rotation = stairDown.transform.rotation * hatch.transform.rotation;
            }
            else GuildSteps.Trapdoor(stairDown.transform.position + Vector3.down * 0.9f);
            HideLook(stairDown.transform);

            var desk = Art2.TrySpawn(Art2.Guild + "GuildDesk.fbx", "GuildDesk", room);
            if (desk != null) Put(desk, new Vector3(2.6f, 0f, 7.2f), 0f);
            var chair = Art2.TrySpawn(Art2.Guild + "GuildChair.fbx", "GuildChair", room);
            if (chair != null) Put(chair, new Vector3(2.6f, 0f, 5.9f), 0f);

            if (!Art2.Has(Art2.Guild + "HangingLamp.fbx")) return;
            for (int i = 0; i < lampSpots.Length; i++)
            {
                var lamp = Art2.TrySpawn(Art2.Guild + "HangingLamp.fbx", "GuildLampModel_" + (i + 1), room);
                Put(lamp, new Vector3(lampSpots[i].x, height, lampSpots[i].z), i * 40f); // pivot = top of the chain
            }
        }

        // T76: clay lamps on the soot marks of both side walls.
        static void WallLamps(Transform room)
        {
            if (!Art2.Has(Art2.Guild + "WallLamp.fbx")) return;
            foreach (float along in new[] { 2f, 10f, 18f, 26f })
                foreach (float side in new[] { -1f, 1f })
                {
                    var lamp = Art2.TrySpawn(Art2.Guild + "WallLamp.fbx", "GuildWallLamp", room);
                    Put(lamp, new Vector3(14.95f * side, 2.4f, side * (15f - along)), -90f * side);
                }
        }

        // Keeps the model's own import rotation and only adds a turn.
        static void Put(GameObject go, Vector3 local, float yaw)
        {
            go.transform.localPosition = local;
            go.transform.localRotation = Quaternion.Euler(0f, yaw, 0f) * go.transform.localRotation;
        }

        static void HideLook(Transform t)
        {
            if (t == null) return;
            var r = t.GetComponent<MeshRenderer>();
            if (r != null) r.enabled = false;
        }
    }
}

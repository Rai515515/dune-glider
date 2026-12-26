// T88: hangs Duet's parcel and lantern on Sora's bones (he stands in his T-pose while the scene is built).
using DuneGlider.Player;
using DuneGlider.World;
using UnityEngine;

namespace DuneTools
{
    public static class WornArt
    {
        const string Items = ArtLookup.Root + "items/fbx/";

        public static void Attach(GameObject player)
        {
            var sora = player.transform.Find("SoraVisual");
            if (sora == null) return;
            var worn = player.AddComponent<WornGear>();
            // Metres from the ground between his feet: right, up, forward.
            worn.parcel = Hang(sora, "PetalParcel.fbx", "WornParcel", "Spine", new Vector3(0f, 1.13f, -0.165f), Quaternion.Euler(-90f, 0f, 0f));
            worn.lantern = Hang(sora, "HandLantern.fbx", "WornLantern", "Hips", new Vector3(0.255f, 0.97f, 0.02f), Quaternion.identity);
        }

        static GameObject Hang(Transform sora, string file, string name, string bone, Vector3 at, Quaternion turn)
        {
            Transform holder = Bone(sora, bone);
            if (holder == null) { Debug.LogWarning("[DuneTools] Sora has no bone " + bone); return null; }
            var go = Art2.TrySpawn(Items + file, name, null);
            if (go == null) return null;
            foreach (var lod in go.GetComponentsInChildren<ArtLod>(true)) lod.lod0Fraction = 0f;
            go.transform.rotation = sora.rotation * turn * go.transform.rotation;
            go.transform.position = sora.position + sora.rotation * at;
            go.transform.SetParent(holder, true);
            go.SetActive(false);
            return go;
        }

        static Transform Bone(Transform root, string name)
        {
            foreach (var t in root.GetComponentsInChildren<Transform>(true)) if (t.name == name) return t;
            return null;
        }
    }
}

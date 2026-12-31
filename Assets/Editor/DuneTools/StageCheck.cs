// P2: looks from the talking camera to every speaker's face against the real shapes, including cloth such as
// tent roofs, which has no collider in the game. Reports only; nothing in the scene is changed.
using System.Collections.Generic;
using DuneGlider.UI;
using DuneGlider.World;
using UnityEngine;

namespace DuneTools
{
    public static class StageCheck
    {
        public static void Run()
        {
            var meshes = Object.FindObjectsByType<MeshRenderer>(FindObjectsSortMode.None);
            var blocked = new List<string>();
            int checkedCount = 0;
            foreach (var actor in Object.FindObjectsByType<StoryActor>(FindObjectsSortMode.None))
            {
                var body = actor.GetComponentInChildren<Animator>();
                var head = body != null && body.isHuman ? body.GetBoneTransform(HumanBodyBones.Head) : null;
                if (head == null) continue;
                Vector3 ahead = actor.transform.forward;
                ahead.y = 0f;
                Vector3 from = DialogueBox.ShotFrom(head.position, ahead.normalized, out var face);
                checkedCount++;
                string hit = Blocker(meshes, actor.transform.root, from, face + (from - face).normalized * 0.25f);
                if (hit != null) blocked.Add(actor.name + " behind " + hit);
            }
            string summary = "checked " + checkedCount + " speakers, blocked " + blocked.Count;
            Debug.Log("[DuneTools] STAGE CHECK: " + summary + " " + string.Join("; ", blocked));
            // A GitHub note, so the result can be read without downloading the log.
            Debug.Log("::notice title=Stage camera check::" + summary + "%0A" + string.Join("%0A", blocked));
        }

        static string Blocker(MeshRenderer[] meshes, Transform self, Vector3 from, Vector3 to)
        {
            var ray = new Ray(from, (to - from).normalized);
            float length = Vector3.Distance(from, to);
            foreach (var r in meshes)
            {
                if (!r.enabled || r.transform.root == self || !r.name.EndsWith("_LOD0") && r.name.Contains("_LOD")) continue;
                if (!r.bounds.IntersectRay(ray, out float near) || near > length) continue;
                var filter = r.GetComponent<MeshFilter>();
                if (filter == null || filter.sharedMesh == null) continue;
                var probe = new GameObject("StageProbe");
                probe.transform.SetPositionAndRotation(r.transform.position, r.transform.rotation);
                probe.transform.localScale = r.transform.lossyScale;
                var shape = probe.AddComponent<MeshCollider>();
                shape.sharedMesh = filter.sharedMesh;
                Physics.SyncTransforms();
                bool hit = shape.Raycast(ray, out _, length);
                Object.DestroyImmediate(probe);
                if (hit) return r.transform.root.name + "/" + r.name;
            }
            return null;
        }
    }
}

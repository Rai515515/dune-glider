// T40/T42: measures character heights and logs which Animator controller/avatar each character has.
using System.Collections.Generic;
using DuneGlider.Player;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace DuneGlider.UI
{
    public static class PhotoTourReport
    {
        public static void MeasureCharacters(List<string> heights)
        {
            var player = Object.FindAnyObjectByType<PlayerMotor>();
            Transform sora = null;
            if (player != null)
            {
                sora = player.transform.Find("SoraVisual");
                if (sora == null)
                {
                    var anim = player.GetComponentInChildren<Animator>(true);
                    if (anim != null) sora = anim.transform;
                }
            }
            AddHeight(heights, "Sora", sora);

            string[] npcNames = { "GearSeller", "FoodSeller", "CityGuard_1", "CityGuard_2",
                "Villager_1", "Villager_2", "RebelLeader", "GuildMaster" };
            foreach (var n in npcNames) AddHeight(heights, n, FindInScene(n));
        }

        static string F(Vector3 v) =>
            v.x.ToString("0.00") + ", " + v.y.ToString("0.00") + ", " + v.z.ToString("0.00");

        static void AddHeight(List<string> heights, string name, Transform root)
        {
            if (root == null)
            {
                heights.Add(name + ": MISSING");
                Debug.Log("[PhotoTour] height " + name + ": MISSING");
                return;
            }
            Bounds b = MeasureBounds(root);
            var anim = root.GetComponentInChildren<Animator>(true);
            string human = anim == null ? "no-animator" :
                "humanoid=" + anim.isHuman + " avatar=" + (anim.avatar != null) +
                " controller=" + (anim.runtimeAnimatorController != null ? anim.runtimeAnimatorController.name : "NONE");
            string line = name + " pos=(" + F(root.position) + ") height=" + b.size.y.ToString("0.000") +
                "m size=(" + b.size.x.ToString("0.000") + ", " + b.size.y.ToString("0.000") + ", " +
                b.size.z.ToString("0.000") + ") " + human;
            heights.Add(line);
            Debug.Log("[PhotoTour] height " + line);
        }

        static Bounds MeasureBounds(Transform root)
        {
            Bounds total = new Bounds(root.position, Vector3.zero);
            bool any = false;
            foreach (var r in root.GetComponentsInChildren<Renderer>(true))
            {
                if (r is ParticleSystemRenderer || r is LineRenderer || r is TrailRenderer) continue;
                Bounds lb = r.localBounds;
                if (lb.size.sqrMagnitude < 1e-9f)
                {
                    var mf = r.GetComponent<MeshFilter>();
                    if (mf != null && mf.sharedMesh != null) lb = mf.sharedMesh.bounds;
                    else if (r is SkinnedMeshRenderer smr && smr.sharedMesh != null) lb = smr.sharedMesh.bounds;
                }
                Vector3 min = Vector3.one * float.MaxValue, max = Vector3.one * float.MinValue;
                for (int i = 0; i < 8; i++)
                {
                    Vector3 sign = new Vector3((i & 1) == 0 ? -1f : 1f, (i & 2) == 0 ? -1f : 1f, (i & 4) == 0 ? -1f : 1f);
                    Vector3 c = lb.center + Vector3.Scale(lb.extents, sign);
                    Vector3 w = r.transform.TransformPoint(c);
                    min = Vector3.Min(min, w);
                    max = Vector3.Max(max, w);
                }
                Bounds b = new Bounds((min + max) * 0.5f, max - min);
                if (b.size.sqrMagnitude < 1e-9f) continue;
                if (!any) { total = b; any = true; } else total.Encapsulate(b);
            }
            return total;
        }

        static Transform FindInScene(string name)
        {
            foreach (var root in SceneManager.GetActiveScene().GetRootGameObjects())
            {
                if (root.name == name) return root.transform;
                foreach (var t in root.GetComponentsInChildren<Transform>(true))
                    if (t.name == name) return t;
            }
            return null;
        }
    }
}

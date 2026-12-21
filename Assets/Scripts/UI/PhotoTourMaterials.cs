// T43 item 1: photo tour experiment tex_A..tex_E (Sora front + a city wall, same camera).
// A = current material, B = no metallic map (metallic 0), C = no occlusion map,
// D = no normal map, E = albedo only. Only runtime copies are changed; scene assets stay untouched.
using System.Collections;
using System.Collections.Generic;
using DuneGlider.Player;
using UnityEngine;

namespace DuneGlider.UI
{
    public static class PhotoTourMaterials
    {
        static readonly string[] Letters = { "A", "B", "C", "D", "E" };

        struct Target
        {
            public Renderer renderer;
            public Material[] originals;
        }

        public static IEnumerator Run(Terrain terrain, PlayerMotor player,
            System.Func<string, Vector3, Vector3, float, float, IEnumerator> shot, List<string> notes)
        {
            if (terrain == null || player == null || shot == null) yield break;
            Transform sora = player.transform.Find("SoraVisual");
            if (sora == null) sora = player.transform;
            GameObject wall = GameObject.Find("CityWall_1");
            if (wall == null) wall = GameObject.Find("CityGate");
            if (wall == null)
            {
                notes.Add("tex_A..E: SKIPPED (no city wall found in scene)");
                yield break;
            }

            bool wasActive = player.gameObject.activeSelf;
            Vector3 oldPos = player.transform.position;
            Quaternion oldRot = player.transform.rotation;
            player.gameObject.SetActive(true);

            // Sora stands just inside the city wall, facing the camera; the wall fills the background.
            Vector3 wallPos = wall.transform.position;
            Vector3 soraPos = new Vector3(wallPos.x - 2.6f, 0f, wallPos.z);
            float groundY = terrain.SampleHeight(soraPos) + terrain.transform.position.y;
            player.transform.position = new Vector3(soraPos.x, groundY + 1.02f, soraPos.z);
            Quaternion facing = Quaternion.Euler(0f, -90f, 0f);
            player.transform.rotation = facing;
            Vector3 fwd = facing * Vector3.forward;
            Vector3 pos = player.transform.position;
            Vector3 camPos = pos + fwd * 3.6f + Vector3.up * 0.15f;
            Vector3 look = pos + Vector3.up * -0.02f;

            var targets = new List<Target>();
            Collect(targets, sora);
            Collect(targets, wall.transform);
            Animator soraAnim = sora.GetComponentInChildren<Animator>(true);
            float animSpeed = soraAnim != null ? soraAnim.speed : 1f;
            if (soraAnim != null) soraAnim.speed = 0f;   // same pose for A..E, only materials change

            bool anyOcclusion = false;
            foreach (var t in targets)
                foreach (var m in t.originals)
                    if (m != null && m.HasProperty("_OcclusionMap") && m.GetTexture("_OcclusionMap") != null)
                        anyOcclusion = true;
            notes.Add("tex_A..E: Sora=" + sora.name + " wall=" + wall.name + " renderers=" + targets.Count +
                      " occlusionMapOnCurrentMaterial=" + anyOcclusion +
                      " (A=pre-fix wiring with the old occlusion map re-attached from Resources/ArtV3Diag," +
                      " B=no metallic, C=fixed/no occlusion, D=no normal, E=albedo only)");

            yield return null; // let the moved player render once before the first shot
            for (int v = 0; v < Letters.Length; v++)
            {
                string letter = Letters[v];
                var clones = new List<Material>();
                int attached = ApplyVariant(targets, letter, clones);
                if (letter == "A")
                {
                    notes.Add("tex_A old occlusion maps re-attached on " + attached + " of " + clones.Count + " materials");
                    Debug.Log("[PhotoTour] tex_A old occlusion maps re-attached on " + attached + " of " + clones.Count);
                }
                yield return shot("tex_" + letter, camPos, look, 42f, 10f);
                Restore(targets, clones);
                yield return null;
            }

            if (soraAnim != null) soraAnim.speed = animSpeed;
            player.transform.position = oldPos;
            player.transform.rotation = oldRot;
            player.gameObject.SetActive(wasActive);
        }

        static void Collect(List<Target> targets, Transform root)
        {
            foreach (var r in root.GetComponentsInChildren<Renderer>(true))
            {
                if (r is ParticleSystemRenderer || r is LineRenderer || r is TrailRenderer) continue;
                Material[] mats = r.sharedMaterials;
                if (mats == null || mats.Length == 0) continue;
                targets.Add(new Target { renderer = r, originals = (Material[])mats.Clone() });
            }
        }

        static int ApplyVariant(List<Target> targets, string letter, List<Material> clones)
        {
            int attached = 0;
            foreach (var t in targets)
            {
                var mats = new Material[t.originals.Length];
                for (int i = 0; i < mats.Length; i++)
                {
                    Material src = t.originals[i];
                    if (src == null) continue;
                    Material m = new Material(src);
                    clones.Add(m);
                    if (Modify(m, src.name, letter)) attached++;
                    mats[i] = m;
                }
                t.renderer.sharedMaterials = mats;
            }
            return attached;
        }

        // Returns true if the old occlusion map was re-attached (diagnosis variant A).
        static bool Modify(Material m, string sourceName, string letter)
        {
            // T43 item 1: A rebuilds the old material: re-attach the old occlusion map if present.
            if (letter == "A")
            {
                string prefix = sourceName.Replace(" (Instance)", "");
                if (prefix.StartsWith("M_")) prefix = prefix.Substring(2);
                Texture2D occ = Resources.Load<Texture2D>("ArtV3Diag/" + prefix + "_Occlusion");
                if (occ == null) return false;
                m.SetTexture("_OcclusionMap", occ);
                m.SetFloat("_OcclusionStrength", 1f);
                m.EnableKeyword("_OCCLUSIONMAP");
                return true;
            }
            if (letter == "B" || letter == "E")
            {
                m.SetTexture("_MetallicGlossMap", null);
                m.SetFloat("_Metallic", 0f);
                m.DisableKeyword("_METALLICSPECGLOSSMAP");
                // The map also carried smoothness (alpha); scalar 1 would turn the surface into a mirror.
                m.SetFloat("_Smoothness", letter == "E" ? 0.12f : 0.25f);
            }
            if (letter == "C" || letter == "E")
            {
                m.SetTexture("_OcclusionMap", null);
                m.SetFloat("_OcclusionStrength", 0f);
                m.DisableKeyword("_OCCLUSIONMAP");
            }
            if (letter == "D" || letter == "E")
            {
                m.SetTexture("_BumpMap", null);
                m.DisableKeyword("_NORMALMAP");
            }
            return false;
        }

        static void Restore(List<Target> targets, List<Material> clones)
        {
            foreach (var t in targets)
                if (t.renderer != null) t.renderer.sharedMaterials = t.originals;
            foreach (var m in clones)
                if (m != null) Object.Destroy(m);
        }
    }
}

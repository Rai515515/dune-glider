// T40/T42: measures character heights and logs which Animator controller/avatar each character has.
using System.Collections.Generic;
using DuneGlider.Player;
using DuneGlider.World;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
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

            string[] npcNames = { "GearSeller", "FoodSeller", "GearSeller_2", "FoodSeller_2",
                "CityGuard_1", "CityGuard_2", "Villager_1", "Villager_2", "Villager_3",
                "Villager_4", "Villager_5", "Villager_6", "RebelLeader", "GuildMaster" };
            foreach (var n in npcNames) AddHeight(heights, n, FindInScene(n));
        }

        static string Col(Color c) =>
            c.r.ToString("0.00") + ", " + c.g.ToString("0.00") + ", " + c.b.ToString("0.00");

        // T45: reports the live light, fog, sky, post-process volume and terrain layer setup.
        public static void LightingReport(Terrain terrain, List<string> lines)
        {
            var sun = RenderSettings.sun;
            if (sun != null)
                lines.Add("sun color=(" + Col(sun.color) + ") intensity=" + sun.intensity.ToString("0.00") +
                          " shadows=" + sun.shadows + " strength=" + sun.shadowStrength.ToString("0.00") +
                          " pitch=" + sun.transform.eulerAngles.x.ToString("0.0"));
            else lines.Add("sun MISSING");
            lines.Add("fog=" + RenderSettings.fog + " mode=" + RenderSettings.fogMode +
                      " density=" + RenderSettings.fogDensity.ToString("0.0000") +
                      " color=(" + Col(RenderSettings.fogColor) + ")");
            var sky = RenderSettings.skybox;
            if (sky != null)
                lines.Add("sky shader=" + sky.shader.name +
                          " tint=(" + Col(sky.GetColor("_SkyTint")) + ")" +
                          " exposure=" + sky.GetFloat("_Exposure").ToString("0.00") +
                          " atmosphere=" + sky.GetFloat("_AtmosphereThickness").ToString("0.00"));
            else lines.Add("sky MISSING");
            var vol = UnityEngine.Object.FindAnyObjectByType<Volume>();
            if (vol != null && vol.sharedProfile != null)
            {
                var profile = vol.sharedProfile;
                string names = "", detail = "";
                foreach (var c in profile.components)
                {
                    if (c == null) continue;
                    names += (names.Length > 0 ? ", " : "") + c.GetType().Name;
                }
                if (profile.TryGet<Tonemapping>(out var tone)) detail += " tonemap=" + tone.mode.value;
                if (profile.TryGet<Bloom>(out var bloom))
                    detail += " bloom=" + bloom.intensity.value.ToString("0.00") +
                              " threshold=" + bloom.threshold.value.ToString("0.00");
                if (profile.TryGet<ColorAdjustments>(out var grade))
                    detail += " warmFilter=(" + Col(grade.colorFilter.value) + ")" +
                              " contrast=" + grade.contrast.value.ToString("0.0");
                if (profile.TryGet<WhiteBalance>(out var wb))
                    detail += " temperature=" + wb.temperature.value.ToString("0.0");
                lines.Add("volume global=" + vol.isGlobal + " profile=" + profile.name +
                          " components=[" + names + "]" + detail);
            }
            else lines.Add("volume MISSING");
            var rp = GraphicsSettings.currentRenderPipeline as UniversalRenderPipelineAsset;
            if (rp != null)
                lines.Add("URP asset=" + rp.name + " shadowDistance=" + rp.shadowDistance.ToString("0") +
                          " cascades=" + rp.shadowCascadeCount + " shadowmap=" + rp.mainLightShadowmapResolution +
                          " msaa=" + rp.msaaSampleCount);
            else lines.Add("URP asset MISSING");
            // T45: report ambient occlusion supplied by the URP renderer assets.
            string ao = "none";
            foreach (var rd in Resources.FindObjectsOfTypeAll<ScriptableRendererData>())
            {
                if (rd == null) continue;
                foreach (var f in rd.rendererFeatures)
                    if (f != null && f.GetType().Name.Contains("ScreenSpaceAmbientOcclusion"))
                        ao = rd.name + " active=" + f.isActive;
            }
            lines.Add("ambient occlusion: " + ao);
            if (terrain != null && terrain.terrainData != null)
            {
                var layers = terrain.terrainData.terrainLayers;
                string ls = "";
                for (int i = 0; i < layers.Length; i++)
                {
                    var l = layers[i];
                    ls += (i > 0 ? ", " : "") + (l != null && l.diffuseTexture != null ? l.diffuseTexture.name : "none") +
                          " tile=" + (l != null ? l.tileSize.x.ToString("0") + "m" : "?");
                }
                lines.Add("terrain layers=" + layers.Length + " [" + ls + "] alphamapRes=" +
                          terrain.terrainData.alphamapResolution);
            }
        }

        // T43 item 2/3: logs every placed piece's bottom-vs-ground gap and up direction; warns if > 0.2 m.
        public static void GroundingReport(Terrain terrain, List<string> lines)
        {
            if (terrain == null) { lines.Add("Grounding check: SKIPPED (no terrain)"); return; }
            var names = new List<string>
            {
                "CityGate", "GuildHall", "HomeDome", "HomeYard",
                "CheckpointTent_A", "CheckpointTent_B", "RebelTent_1", "RebelTent_2",
                "Campfire", "Banner", "SupplyPile", "WindScreen_1", "WindScreen_2"
            };
            var roots = UnityEngine.SceneManagement.SceneManager.GetActiveScene().GetRootGameObjects();
            var generated = new List<string>();
            string[] prefixes = { "CityWall_", "HouseSmall_", "HouseTall_", "MarketStall_",
                "OasisBank", "OasisWell", "OasisPalm_", "OasisReed_", "OasisGrass_",
                "RockCluster_", "SafeRockEdge_", "ScatterGrass_", "ScatterRock_",
                "HomeSandDrift", "CampProp_" };
            foreach (var root in roots)
                foreach (var prefix in prefixes)
                    if (root.name.StartsWith(prefix)) { generated.Add(root.name); break; }
            generated.Sort((a, b) => {
                int pa = PrefixRank(a), pb = PrefixRank(b);
                if (pa != pb) return pa - pb;
                return ParseIndex(a).CompareTo(ParseIndex(b));
            });
            names.AddRange(generated);

            int found = 0, warnings = 0;
            float maxAbs = 0f;
            foreach (var name in names)
            {
                Transform t = FindInScene(name);
                if (t == null) { lines.Add("Grounding MISSING " + name); continue; }
                found++;
                Bounds b = MeasureBounds(t);
                // Sample under the footprint (bounds) centre, not the prefab pivot (some are off-centre).
                float ground = terrain.SampleHeight(new Vector3(b.center.x, 0f, b.center.z)) + terrain.transform.position.y;
                float diff = b.min.y - ground;
                float abs = Mathf.Abs(diff);
                if (abs > maxAbs) maxAbs = abs;
                Vector3 up = t.up;
                float pivotOff = Mathf.Sqrt((b.center.x - t.position.x) * (b.center.x - t.position.x) +
                                            (b.center.z - t.position.z) * (b.center.z - t.position.z));
                string line = "Grounding " + name + " bottom=" + b.min.y.ToString("0.000") +
                              " ground=" + ground.ToString("0.000") + " diff=" + diff.ToString("0.000") +
                              " pivotOff=" + pivotOff.ToString("0.00") + "m" +
                              " up=(" + F(up) + ")";
                lines.Add(line);
                Debug.Log("[PhotoTour] " + line);
                if (abs > 0.2f || up.y < 0.99f)
                {
                    warnings++;
                    string warn = "Grounding WARN " + name + " bottom is " + diff.ToString("0.00") +
                                  " m from ground, up=(" + F(up) + ")";
                    lines.Add(warn);
                    Debug.LogWarning("[PhotoTour] " + warn);
                }
            }
            string summary = "Grounding check: " + (warnings == 0 ? "PASS" : "FAIL") +
                             " pieces=" + found + " warnings=" + warnings +
                             " maxAbsDiff=" + maxAbs.ToString("0.000") + "m (limit 0.20m)";
            lines.Add(summary);
            Debug.Log("[PhotoTour] " + summary);
        }

        // T44: checks the built city against the layout data (counts, gate direction, clear walking route).
        public static void CityLayoutReport(Terrain terrain, List<string> lines)
        {
            var roots = SceneManager.GetActiveScene().GetRootGameObjects();
            int walls = 0, small = 0, tall = 0, stalls = 0, gateFound = 0;
            Transform gate = null, guild = null;
            foreach (var root in roots)
            {
                if (root.name == "CityGate") { gateFound++; gate = root.transform; }
                if (root.name == "GuildHall") guild = root.transform;
                if (root.name.StartsWith("CityWall_")) walls++;
                if (root.name.StartsWith("HouseSmall_")) small++;
                if (root.name.StartsWith("HouseTall_")) tall++;
                if (root.name.StartsWith("MarketStall_")) stalls++;
            }
            var expected = CityLayout.BuildHouseSlots();
            int houses = small + tall;
            bool countsOk = gateFound == 1 && walls == CityLayout.WallSegments - 1 &&
                            houses == expected.Count && stalls == CityLayout.StallAngles.Length &&
                            guild != null;
            bool gateFacesHome = false;
            if (gate != null)
            {
                Vector3 toHome = new Vector3(CityLayout.HomeX - CityLayout.CenterX, 0f,
                    CityLayout.HomeZ - CityLayout.CenterZ).normalized;
                Vector3 fwd = gate.forward; fwd.y = 0f;
                gateFacesHome = fwd.sqrMagnitude > 0.01f && Vector3.Dot(fwd.normalized, toHome) > 0.99f;
            }
            bool routeClear = CityLayout.IsRouteClear(0.25f);
            bool pass = countsOk && gateFacesHome && routeClear;
            string summary = "City layout check: " + (pass ? "PASS" : "FAIL") +
                             " walls=" + walls + " gate=" + gateFound +
                             " houses=" + houses + " (small=" + small + " tall=" + tall +
                             " expected=" + expected.Count + ")" +
                             " stalls=" + stalls + " guild=" + (guild != null) +
                             " gateFacesHome=" + gateFacesHome + " routeClear=" + routeClear +
                             " wallRadius=" + CityLayout.WallRadius;
            lines.Add(summary);
            Debug.Log("[PhotoTour] " + summary);
        }

        static int PrefixRank(string name)
        {
            if (name.StartsWith("CityWall_")) return 0;
            if (name.StartsWith("HouseSmall_")) return 1;
            if (name.StartsWith("HouseTall_")) return 2;
            if (name.StartsWith("MarketStall_")) return 3;
            return 4;
        }

        static int ParseIndex(string name)
        {
            int i = name.LastIndexOf('_');
            return i >= 0 && int.TryParse(name.Substring(i + 1), out int n) ? n : 0;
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

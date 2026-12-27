// ART TEST ONLY (branch art-test/people-v2). Builds a small "photo studio" player holding every
// person with the game's own import rules, materials and clips, and writes an import report.
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using DuneGlider.UI;
using UnityEditor;
using UnityEditor.Build.Reporting;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;

namespace DuneTools
{
    public static class PeopleStudio
    {
        static readonly string[,] People =
        {
            { "sora", "Sora" }, { "npc_regent_vael", "RegentVael" }, { "npc_rebel_leader", "RebelLeader" },
            { "npc_guild_master", "GuildMaster" }, { "npc_gear_seller", "GearSeller" },
            { "npc_food_seller", "FoodSeller" }, { "npc_city_guard", "CityGuard" }, { "npc_villager", "Villager" },
            { "npc_healer", "Healer" }, { "npc_scout", "Scout" }, { "npc_oasis_elder", "OasisElder" },
            { "npc_town_a", "TownA" }, { "npc_town_b", "TownB" }, { "npc_town_c", "TownC" }, { "npc_town_d", "TownD" },
            { "npc_royal_captain", "RoyalCaptain" }
        };

        static readonly StringBuilder Report = new StringBuilder();
        static readonly List<string> Logs = new List<string>();
        static string current = "";

        public static void Build()
        {
            try
            {
                string output = Arg("-customBuildPath") ?? "build/StandaloneLinux64/Studio.x86_64";
                string folder = Path.GetDirectoryName(Path.GetFullPath(output));
                Directory.CreateDirectory(folder);

                ProjectSetup.Run();
                UiImport.EnsureImported();
                Application.logMessageReceived += Collect;
                for (int i = 0; i < People.GetLength(0); i++)
                {
                    string dir = ArtV3Import.ArtRoot + "/" + People[i, 0];
                    if (!Directory.Exists(dir)) continue;
                    foreach (var file in Directory.GetFiles(dir, "*", SearchOption.AllDirectories))
                    {
                        if (file.EndsWith(".meta")) continue;
                        current = file.Replace('\\', '/');
                        AssetDatabase.ImportAsset(current, ImportAssetOptions.ForceUpdate);
                    }
                }
                current = "(shared steps)";
                ArtV3Import.EnsureModelsImported();
                ArtV3Import.SetupFolder(ArtV3Import.ArtRoot);
                AnimationBuilder.Build();

                BuildScene();
                Application.logMessageReceived -= Collect;
                Report.AppendLine("== warnings and errors while importing (" + Logs.Count + ")");
                foreach (var l in Logs.Distinct().Take(120)) Report.AppendLine(l);
                File.WriteAllText(Path.Combine(folder, "import_report.txt"), Report.ToString());
                Debug.Log(Report.ToString());

                PlayerSettings.SetUseDefaultGraphicsAPIs(BuildTarget.StandaloneLinux64, false);
                PlayerSettings.SetGraphicsAPIs(BuildTarget.StandaloneLinux64,
                    new[] { GraphicsDeviceType.OpenGLCore, GraphicsDeviceType.Vulkan });
                var report = BuildPipeline.BuildPlayer(new BuildPlayerOptions
                {
                    scenes = new[] { "Assets/Generated/PeopleStudio.unity" },
                    locationPathName = output,
                    target = BuildTarget.StandaloneLinux64
                });
                bool ok = report.summary.result == BuildResult.Succeeded;
                if (ok) Debug.Log("Build succeeded!");
                EditorApplication.Exit(ok ? 0 : 1);
            }
            catch (Exception e)
            {
                Debug.LogException(e);
                EditorApplication.Exit(1);
            }
        }

        static void Collect(string text, string stack, LogType type)
        {
            if (type != LogType.Log) Logs.Add(Path.GetFileName(current) + " -> " + type + ": " + text.Replace('\n', ' '));
        }

        static void BuildScene()
        {
            var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);

            var camGo = new GameObject("Main Camera") { tag = "MainCamera" };
            var cam = camGo.AddComponent<Camera>();
            cam.clearFlags = CameraClearFlags.SolidColor;
            cam.backgroundColor = new Color(0.55f, 0.62f, 0.70f);
            cam.nearClipPlane = 0.05f;

            var sun = new GameObject("Sun").AddComponent<Light>();
            sun.type = LightType.Directional;
            sun.color = new Color(1f, 0.94f, 0.83f);
            sun.intensity = 1.25f;
            sun.shadows = LightShadows.Soft;
            sun.transform.rotation = Quaternion.Euler(38f, 150f, 0f);
            RenderSettings.sun = sun;
            RenderSettings.ambientMode = AmbientMode.Trilight;
            RenderSettings.ambientSkyColor = new Color(0.55f, 0.62f, 0.75f);
            RenderSettings.ambientEquatorColor = new Color(0.52f, 0.46f, 0.40f);
            RenderSettings.ambientGroundColor = new Color(0.36f, 0.27f, 0.18f);

            TestSceneBuilder.EnsureFolder("Assets/Generated");
            var sand = new Material(Shader.Find("Universal Render Pipeline/Lit"));
            sand.SetColor("_BaseColor", new Color(0.72f, 0.57f, 0.38f));
            sand.SetFloat("_Smoothness", 0.05f);
            AssetDatabase.CreateAsset(sand, "Assets/Generated/StudioSand.mat");
            var ground = GameObject.CreatePrimitive(PrimitiveType.Plane);
            ground.transform.localScale = new Vector3(5f, 1f, 5f);
            ground.GetComponent<Renderer>().sharedMaterial = sand;

            var shoot = new GameObject("PeopleShoot").AddComponent<PeopleShoot>();
            var people = new List<GameObject>();
            for (int i = 0; i < People.GetLength(0); i++)
            {
                string name = People[i, 1];
                string path = ArtV3Import.ArtRoot + "/" + People[i, 0] + "/fbx/" + name + ".fbx";
                Report.AppendLine("== " + name);
                if (AssetDatabase.LoadAssetAtPath<GameObject>(path) == null)
                {
                    Report.AppendLine("  FAIL: model file did not import");
                    continue;
                }
                var go = ArtLookup.Spawn(path, PrimitiveType.Capsule, Vector3.one, Color.magenta, name);
                go.transform.position = Vector3.zero;
                Check(go, path);
                people.Add(go);
            }
            shoot.people = people.ToArray();

            var idle = Ual("Idle_Loop");
            var walk = Ual("Walk_Loop");
            var jog = Ual("Jog_Fwd_Loop");
            var talk = Ual("Idle_Talking_Loop");
            shoot.clips = new[] { idle, walk, jog, talk };
            shoot.boardClips = Art2.Has(Art2.BoardClips)
                ? Art2.Clips(Art2.BoardClips).Values.Distinct().ToArray() : new AnimationClip[0];
            Report.AppendLine("== clips: " + string.Join(", ", shoot.clips.Select(c => c ? c.name : "MISSING")));
            Report.AppendLine("== Sora board clips: " + string.Join(", ",
                shoot.boardClips.Select(c => c.name + (c.humanMotion ? " (humanoid)" : " (generic)"))));
            EditorSceneManager.SaveScene(scene, "Assets/Generated/PeopleStudio.unity");
        }

        static AnimationClip Ual(string name)
        {
            foreach (var path in new[] { UalImport.Ual1Fbx, UalImport.Ual2Fbx })
                foreach (var c in AssetDatabase.LoadAllAssetsAtPath(path).OfType<AnimationClip>())
                    if (!c.name.StartsWith("__preview__") && c.name.Substring(c.name.LastIndexOf('|') + 1) == name) return c;
            return null;
        }

        static void Check(GameObject go, string path)
        {
            var avatar = AssetDatabase.LoadAllAssetsAtPath(path).OfType<Avatar>().FirstOrDefault();
            var anim = go.GetComponentInChildren<Animator>();
            Report.AppendLine("  avatar valid=" + (avatar && avatar.isValid) + " humanoid=" + (avatar && avatar.isHuman));
            if (anim && avatar && avatar.isHuman)
            {
                int mapped = 0;
                for (int b = 0; b < (int)HumanBodyBones.LastBone; b++)
                    if (anim.GetBoneTransform((HumanBodyBones)b)) mapped++;
                Report.AppendLine("  human bones mapped=" + mapped);
            }
            var tris = new SortedDictionary<string, long>();
            var shapes = new SortedSet<string>();
            int renderers = 0, noMaterial = 0, nullBones = 0;
            var missing = new SortedSet<string>();
            foreach (var r in go.GetComponentsInChildren<SkinnedMeshRenderer>(true))
            {
                renderers++;
                var mesh = r.sharedMesh;
                int at = r.name.LastIndexOf("_LOD", StringComparison.Ordinal);
                string lod = at >= 0 ? r.name.Substring(at + 1) : "noLOD";
                tris.TryGetValue(lod, out long n);
                tris[lod] = n + mesh.triangles.Length / 3;
                nullBones += r.bones.Count(b => !b);
                for (int i = 0; i < mesh.blendShapeCount; i++) shapes.Add(mesh.GetBlendShapeName(i));
                var m = r.sharedMaterial;
                if (!m || !m.name.StartsWith("M_")) { noMaterial++; missing.Add(r.name + ": no material"); continue; }
                foreach (var prop in new[] { "_BaseMap", "_BumpMap", "_MetallicGlossMap" })
                    if (!m.GetTexture(prop)) missing.Add(m.name + " lacks " + prop);
            }
            Report.AppendLine("  meshes=" + renderers + " without material=" + noMaterial + " empty bone slots=" + nullBones);
            Report.AppendLine("  triangles " + string.Join(" ", tris.Select(t => t.Key + "=" + t.Value)));
            Report.AppendLine("  blend shapes: " + string.Join(", ", shapes));
            Report.AppendLine("  LODGroup=" + (go.GetComponentInChildren<LODGroup>(true) != null));
            if (missing.Count > 0) Report.AppendLine("  MISSING: " + string.Join("; ", missing));
        }

        static string Arg(string name)
        {
            var args = Environment.GetCommandLineArgs();
            for (int i = 0; i < args.Length - 1; i++)
                if (args[i] == name) return args[i + 1];
            return null;
        }
    }
}

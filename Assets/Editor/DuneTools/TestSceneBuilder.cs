// Builds the small test scene "TestDesert" entirely from code:
// sun, sky, haze, a 200 m patch of dunes, a placeholder player capsule and a camera.
// Runs as part of RebuildAll (cloud build, or menu DuneTools > Rebuild Everything). Safe to run again.
// To change the scene, change THIS FILE and run it again. Never edit the .unity file.
using System.IO;
using DuneGlider.CameraRig;
using DuneGlider.Player;
using DuneGlider.Survival;
using DuneGlider.UI;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;

namespace DuneTools
{
    public static class TestSceneBuilder
    {
        public const string ScenePath = "Assets/Scenes/Generated/TestDesert.unity";
        public const string GenFolder = "Assets/Generated/TestDesert";

        const float GroundSize = 200f;   // metres
        const int GroundCells = 128;     // grid cells per side
        const float DuneHeight = 9f;     // metres

        [MenuItem("DuneTools/Build Test Desert Scene")]
        public static void Build()
        {
            EnsureFolder("Assets/Scenes/Generated");
            EnsureFolder(GenFolder);

            var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);

            // --- Sun ---
            var sunGo = new GameObject("Sun");
            var sun = sunGo.AddComponent<Light>();
            sun.type = LightType.Directional;
            sun.color = new Color(1f, 0.9f, 0.76f);
            sun.intensity = 1.6f;
            sun.shadows = LightShadows.Soft;
            sunGo.transform.rotation = Quaternion.Euler(32f, -40f, 0f);
            RenderSettings.sun = sun;

            // --- Sky ---
            var skyShader = FindShaderOrFail("Skybox/Procedural");
            var sky = new Material(skyShader);
            sky.SetFloat("_AtmosphereThickness", 1.25f);
            sky.SetColor("_SkyTint", new Color(0.62f, 0.58f, 0.55f));
            sky.SetColor("_GroundColor", new Color(0.55f, 0.45f, 0.35f));
            SaveAsset(sky, GenFolder + "/Sky.mat");
            RenderSettings.skybox = sky;

            // --- Ambient light + desert haze ---
            RenderSettings.ambientMode = AmbientMode.Trilight;
            RenderSettings.ambientSkyColor = new Color(0.62f, 0.66f, 0.75f);
            RenderSettings.ambientEquatorColor = new Color(0.78f, 0.66f, 0.52f);
            RenderSettings.ambientGroundColor = new Color(0.45f, 0.36f, 0.27f);
            RenderSettings.fog = true;
            RenderSettings.fogMode = FogMode.Exponential;
            RenderSettings.fogDensity = 0.006f;
            RenderSettings.fogColor = new Color(0.86f, 0.74f, 0.58f);

            // --- Ground (dunes) ---
            Mesh mesh = BuildDuneMesh();
            SaveAsset(mesh, GenFolder + "/DuneMesh.asset");

            var litShader = FindShaderOrFail("Universal Render Pipeline/Lit");
            var sand = new Material(litShader);
            sand.SetColor("_BaseColor", new Color(0.86f, 0.70f, 0.48f));
            sand.SetFloat("_Smoothness", 0.12f);
            SaveAsset(sand, GenFolder + "/SandPlaceholder.mat");

            var ground = new GameObject("Ground");
            ground.AddComponent<MeshFilter>().sharedMesh = mesh;
            ground.AddComponent<MeshRenderer>().sharedMaterial = sand;
            ground.AddComponent<MeshCollider>().sharedMesh = mesh;

            // --- Player placeholder (capsule, 2 m tall) ---
            var player = GameObject.CreatePrimitive(PrimitiveType.Capsule);
            player.name = "Player";
            player.tag = "Player";
            Object.DestroyImmediate(player.GetComponent<CapsuleCollider>());
            var cc = player.AddComponent<CharacterController>();
            cc.height = 2f;
            cc.radius = 0.4f;
            cc.center = Vector3.zero;
            player.transform.position = new Vector3(0f, HeightAt(0f, 0f) + 1.3f, 0f);
            var reader = player.AddComponent<PlayerInputReader>();
            player.AddComponent<PlayerMotor>();
            player.AddComponent<SlideController>();
            player.AddComponent<Health>();
            player.AddComponent<SurvivalMeters>();
            player.AddComponent<DebugHud>();
            player.AddComponent<TouchControls>();

            // --- Camera ---
            var camGo = new GameObject("Main Camera");
            camGo.tag = "MainCamera";
            var cam = camGo.AddComponent<Camera>();
            cam.nearClipPlane = 0.2f;
            cam.farClipPlane = 1500f;
            camGo.AddComponent<AudioListener>();
            var follow = camGo.AddComponent<ThirdPersonCamera>();
            follow.target = player.transform;
            follow.input = reader;
            camGo.transform.position = player.transform.position + new Vector3(0f, 2.5f, -6f);
            camGo.transform.LookAt(player.transform.position + Vector3.up);

            // --- Save ---
            EditorSceneManager.SaveScene(scene, ScenePath);
            AssetDatabase.SaveAssets(); // the build scene list is set in RebuildAll.cs
            Debug.Log("[DuneTools] TEST SCENE OK: " + ScenePath);
        }

        // Smooth rolling dunes made from Perlin noise. Centre of the patch is (0,0).
        public static float HeightAt(float x, float z)
        {
            float ridges = Mathf.PerlinNoise(x * 0.018f + 10f, z * 0.006f + 10f);
            float rolls = Mathf.PerlinNoise(x * 0.04f + 50f, z * 0.04f + 50f);
            return DuneHeight * (0.75f * ridges + 0.25f * rolls);
        }

        static Mesh BuildDuneMesh()
        {
            int n = GroundCells + 1;
            var verts = new Vector3[n * n];
            var uvs = new Vector2[n * n];
            float step = GroundSize / GroundCells;
            float half = GroundSize * 0.5f;
            for (int iz = 0; iz < n; iz++)
            {
                for (int ix = 0; ix < n; ix++)
                {
                    float x = ix * step - half;
                    float z = iz * step - half;
                    verts[iz * n + ix] = new Vector3(x, HeightAt(x, z), z);
                    uvs[iz * n + ix] = new Vector2(x / 8f, z / 8f); // 8 m texture tiling
                }
            }
            var tris = new int[GroundCells * GroundCells * 6];
            int t = 0;
            for (int iz = 0; iz < GroundCells; iz++)
            {
                for (int ix = 0; ix < GroundCells; ix++)
                {
                    int a = iz * n + ix;
                    int b = a + 1;
                    int c = a + n;
                    int d = c + 1;
                    tris[t++] = a; tris[t++] = c; tris[t++] = b;
                    tris[t++] = b; tris[t++] = c; tris[t++] = d;
                }
            }
            var mesh = new Mesh { name = "DuneMesh" };
            mesh.vertices = verts;
            mesh.uv = uvs;
            mesh.triangles = tris;
            mesh.RecalculateNormals();
            mesh.RecalculateBounds();
            return mesh;
        }

        // ---------- small helpers (other builders may copy these) ----------

        public static void EnsureFolder(string assetPath)
        {
            if (AssetDatabase.IsValidFolder(assetPath)) return;
            Directory.CreateDirectory(assetPath);
            AssetDatabase.Refresh();
        }

        public static void SaveAsset(Object asset, string assetPath)
        {
            if (AssetDatabase.LoadAssetAtPath<Object>(assetPath) != null)
                AssetDatabase.DeleteAsset(assetPath);
            AssetDatabase.CreateAsset(asset, assetPath);
        }

        public static Shader FindShaderOrFail(string shaderName)
        {
            var shader = Shader.Find(shaderName);
            if (shader == null)
                throw new System.Exception("[DuneTools] Shader not found: " + shaderName +
                                           " (is this a URP project?)");
            return shader;
        }
    }
}

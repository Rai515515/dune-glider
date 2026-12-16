// Scene pieces shared by the builders: sun, sky, haze, player and camera.
using DuneGlider.CameraRig;
using DuneGlider.Combat;
using DuneGlider.Player;
using DuneGlider.Survival;
using DuneGlider.UI;
using UnityEditor;
using UnityEngine;
using UnityEngine.Rendering;

namespace DuneTools
{
    public static class SceneCommon
    {
        public static Light SunAndSky(string folder, float fogDensity)
        {
            var sunGo = new GameObject("Sun");
            var sun = sunGo.AddComponent<Light>();
            sun.type = LightType.Directional;
            sun.color = new Color(1f, 0.9f, 0.76f);
            sun.intensity = 1.6f;
            sun.shadows = LightShadows.Soft;
            sunGo.transform.rotation = Quaternion.Euler(32f, -40f, 0f);
            RenderSettings.sun = sun;

            var sky = new Material(TestSceneBuilder.FindShaderOrFail("Skybox/Procedural"));
            sky.SetFloat("_AtmosphereThickness", 1.25f);
            sky.SetColor("_SkyTint", new Color(0.62f, 0.58f, 0.55f));
            sky.SetColor("_GroundColor", new Color(0.55f, 0.45f, 0.35f));
            TestSceneBuilder.SaveAsset(sky, folder + "/Sky.mat");
            RenderSettings.skybox = sky;

            RenderSettings.ambientMode = AmbientMode.Trilight;
            RenderSettings.ambientSkyColor = new Color(0.62f, 0.66f, 0.75f);
            RenderSettings.ambientEquatorColor = new Color(0.78f, 0.66f, 0.52f);
            RenderSettings.ambientGroundColor = new Color(0.45f, 0.36f, 0.27f);
            RenderSettings.fog = true;
            RenderSettings.fogMode = FogMode.Exponential;
            RenderSettings.fogDensity = fogDensity;
            RenderSettings.fogColor = new Color(0.86f, 0.74f, 0.58f);
            return sun;
        }

        public static Material Lit(string folder, string name, Color color)
        {
            var material = new Material(TestSceneBuilder.FindShaderOrFail("Universal Render Pipeline/Lit"));
            material.SetColor("_BaseColor", color);
            material.SetFloat("_Smoothness", 0.12f);
            TestSceneBuilder.SaveAsset(material, folder + "/" + name + ".mat");
            return material;
        }

        // A primitive with a colour, without its collider unless asked for.
        public static GameObject Shape(PrimitiveType type, string name, Material material, bool collider)
        {
            var go = GameObject.CreatePrimitive(type);
            go.name = name;
            go.GetComponent<MeshRenderer>().sharedMaterial = material;
            if (!collider) Object.DestroyImmediate(go.GetComponent<Collider>());
            return go;
        }

        // Player capsule with walking and sliding, plus the camera that follows it.
        public static GameObject PlayerAndCamera(string folder, Vector3 position)
        {
            var player = Shape(PrimitiveType.Capsule, "Player",
                Lit(folder, "Player", new Color(0.92f, 0.9f, 0.85f)), false);
            player.tag = "Player";
            var body = player.AddComponent<CharacterController>();
            body.height = 2f;
            body.radius = 0.4f;
            body.center = Vector3.zero;
            body.slopeLimit = 50f;
            player.transform.position = position;

            // A dark "face" so you can see which way the capsule is looking.
            var face = Shape(PrimitiveType.Cube, "Face",
                Lit(folder, "Face", new Color(0.2f, 0.15f, 0.12f)), false);
            face.transform.SetParent(player.transform, false);
            face.transform.localPosition = new Vector3(0f, 0.5f, 0.45f);
            face.transform.localScale = new Vector3(0.45f, 0.18f, 0.15f);

            var reader = player.AddComponent<PlayerInputReader>();
            player.AddComponent<PlayerMotor>();
            player.AddComponent<SlideController>();
            player.AddComponent<Health>();
            player.AddComponent<SurvivalMeters>();
            player.AddComponent<DebugHud>();
            player.AddComponent<TouchControls>();

            var wood = Lit(folder, "Spear", new Color(0.35f, 0.22f, 0.12f));
            var held = Shape(PrimitiveType.Cylinder, "HeldSpear", wood, false);
            held.transform.SetParent(player.transform, false);
            held.transform.localPosition = new Vector3(0.55f, 0.1f, 0.1f);
            held.transform.localScale = new Vector3(0.06f, 1f, 0.06f);
            var spear = player.AddComponent<SpearWeapon>();
            spear.heldSpear = held;
            spear.spearMaterial = wood;
            player.GetComponent<TouchControls>().showCombat = true;

            var camGo = new GameObject("Main Camera");
            camGo.tag = "MainCamera";
            var cam = camGo.AddComponent<Camera>();
            cam.nearClipPlane = 0.2f;
            cam.farClipPlane = 2000f;
            camGo.AddComponent<AudioListener>();
            var follow = camGo.AddComponent<ThirdPersonCamera>();
            follow.target = player.transform;
            follow.input = reader;
            camGo.transform.position = position + new Vector3(0f, 2.5f, -6f);
            return player;
        }
    }
}

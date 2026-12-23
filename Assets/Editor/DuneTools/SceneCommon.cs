// Scene pieces shared by the builders: sun, sky, haze, player and camera.
using DuneGlider.Animation;
using DuneGlider.CameraRig;
using DuneGlider.Courier;
using DuneGlider.Player;
using DuneGlider.Survival;
using DuneGlider.UI;
using DuneGlider.World;
using UnityEditor;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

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
            sun.shadowStrength = 0.9f;
            sun.shadowBias = 0.05f;
            sun.shadowNormalBias = 0.4f;
            sunGo.transform.rotation = Quaternion.Euler(32f, -40f, 0f);
            RenderSettings.sun = sun;

            var sky = new Material(TestSceneBuilder.FindShaderOrFail("Skybox/Procedural"));
            sky.SetFloat("_AtmosphereThickness", 1.22f);
            sky.SetFloat("_Exposure", 1.18f);
            sky.SetFloat("_SunSize", 0.035f);
            sky.SetFloat("_SunSizeConvergence", 6f);
            sky.SetColor("_SkyTint", new Color(0.48f, 0.64f, 0.90f));
            sky.SetColor("_GroundColor", new Color(0.72f, 0.58f, 0.42f));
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

        // T45: code-created global Volume profile: ACES tonemap, light warm bloom and a gentle warm grade.
        public static void CreatePostProcess(string folder)
        {
            string path = folder + "/SliceLook.asset";
            var old = AssetDatabase.LoadAssetAtPath<VolumeProfile>(path);
            if (old != null) AssetDatabase.DeleteAsset(path);

            var profile = ScriptableObject.CreateInstance<VolumeProfile>();
            AssetDatabase.CreateAsset(profile, path);

            var tone = profile.Add<Tonemapping>(true);
            tone.mode.Override(TonemappingMode.ACES);
            AssetDatabase.AddObjectToAsset(tone, profile);

            var bloom = profile.Add<Bloom>(true);
            bloom.intensity.Override(0.18f);
            bloom.threshold.Override(1.10f);
            bloom.scatter.Override(0.60f);
            bloom.highQualityFiltering.Override(false);
            bloom.tint.Override(new Color(1f, 0.94f, 0.86f));
            AssetDatabase.AddObjectToAsset(bloom, profile);

            var grade = profile.Add<ColorAdjustments>(true);
            grade.postExposure.Override(0.08f);
            grade.contrast.Override(4f);
            grade.saturation.Override(3f);
            grade.colorFilter.Override(new Color(1f, 0.97f, 0.93f));
            AssetDatabase.AddObjectToAsset(grade, profile);

            var wb = profile.Add<WhiteBalance>(true);
            wb.temperature.Override(4f);
            wb.tint.Override(1f);
            AssetDatabase.AddObjectToAsset(wb, profile);

            EditorUtility.SetDirty(profile);
            AssetDatabase.SaveAssets();

            var go = new GameObject("PostFX");
            var vol = go.AddComponent<Volume>();
            vol.isGlobal = true;
            vol.priority = 1f;
            vol.weight = 1f;
            vol.sharedProfile = profile;
            Debug.Log("[DuneTools] post FX profile created: " + path + " components=" + profile.components.Count);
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

        // Player with Sora and the board (art when present), walking and sliding, plus the camera.
        public static GameObject PlayerAndCamera(string folder, Vector3 position)
        {
            var player = new GameObject("Player");
            player.tag = "Player";
            var body = player.AddComponent<CharacterController>();
            body.height = 2f;
            body.radius = 0.4f;
            body.center = Vector3.zero;
            body.slopeLimit = 50f;
            player.transform.position = position;

            // Sora: the art_v3 model if it is there, else the old capsule look (origin at its middle).
            bool soraArt = AssetDatabase.LoadAssetAtPath<GameObject>(ArtLookup.Sora) != null;
            var sora = ArtLookup.Spawn(ArtLookup.Sora, PrimitiveType.Capsule, Vector3.one,
                new Color(0.92f, 0.9f, 0.85f), "SoraVisual");
            sora.transform.SetParent(player.transform, false);
            sora.transform.localPosition = soraArt ? new Vector3(0f, -1f, 0f) : Vector3.zero;
            sora.transform.localRotation = Quaternion.identity;
            // T73: always the full-detail Sora; she is the one model you look at all the time.
            foreach (var simple in sora.GetComponentsInChildren<ArtLod>(true)) simple.lod0Fraction = 0f;
            foreach (var group in sora.GetComponentsInChildren<LODGroup>(true))
            {
                var levels = group.GetLODs();
                for (int i = 0; i < levels.Length; i++) levels[i].screenRelativeTransitionHeight = 0.02f / (i + 1);
                group.SetLODs(levels);
            }
            if (!soraArt)
            {
                // A dark "face" so you can see which way the capsule is looking.
                var face = Shape(PrimitiveType.Cube, "Face",
                    Lit(folder, "Face", new Color(0.2f, 0.15f, 0.12f)), false);
                face.transform.SetParent(sora.transform, false);
                face.transform.localPosition = new Vector3(0f, 0.5f, 0.45f);
                face.transform.localScale = new Vector3(0.45f, 0.18f, 0.15f);
            }

            // The sand board under the feet, shown only while sliding (art origin is on its base).
            bool boardArt = AssetDatabase.LoadAssetAtPath<GameObject>(ArtLookup.Board) != null;
            var board = ArtLookup.Spawn(ArtLookup.Board, PrimitiveType.Cube, new Vector3(0.35f, 0.05f, 1.4f),
                new Color(0.45f, 0.28f, 0.15f), "Board");
            board.transform.SetParent(player.transform, false);
            board.transform.localPosition = boardArt ? new Vector3(0f, -1f, 0f) : new Vector3(0f, -0.975f, 0f);
            board.transform.localRotation = Quaternion.identity;
            board.SetActive(false);

            var reader = player.AddComponent<PlayerInputReader>();
            player.AddComponent<PlayerMotor>();
            player.AddComponent<SlideController>();
            var spray = player.AddComponent<SlideSpray>();
            var sprayMat = FxArt.Soft(folder, "SlideSpray", "Universal Render Pipeline/Particles/Unlit",
                new Color(0.95f, 0.88f, 0.75f, 0.85f), FxArt.Puff(folder));
            spray.sprayMaterial = sprayMat;
            EngineArt.Attach(folder, player, board.transform); // T74
            player.AddComponent<DuneGlider.Sound.RideSound>();
            player.AddComponent<Tips>();
            player.AddComponent<Health>();
            player.AddComponent<SurvivalMeters>();
            player.AddComponent<DebugHud>();
            player.AddComponent<TouchControls>();
            player.AddComponent<PlayerInteractor>();
            player.AddComponent<CourierState>();

            var pose = player.AddComponent<BoardPose>();
            pose.visual = sora.transform;
            pose.board = board.transform;
            if (Art2.Has(Art2.BoardClips))
            {
                // T55: the riding clips already stand sideways, crouch and lean.
                pose.stanceYaw = 0f;
                pose.crouchDrop = 0f;
                pose.bodyLeanScale = 0.4f;
            }

            // T42: real body animation controller on Sora (generated by AnimationBuilder in RebuildAll).
            var soraAnimator = sora.GetComponentInChildren<Animator>(true);
            var soraController = AssetDatabase.LoadAssetAtPath<RuntimeAnimatorController>(AnimationBuilder.SoraControllerPath);
            if (soraAnimator != null)
            {
                if (soraController != null)
                {
                    soraAnimator.runtimeAnimatorController = soraController;
                    soraAnimator.applyRootMotion = false;
                }
                else Debug.LogWarning("[DuneTools] Sora controller missing: " + AnimationBuilder.SoraControllerPath);
            }
            else Debug.LogWarning("[DuneTools] Sora has no Animator component");

            var animation = player.AddComponent<PlayerAnimation>();
            animation.animator = soraAnimator;
            animation.motor = player.GetComponent<PlayerMotor>();
            animation.slide = player.GetComponent<SlideController>();

            var camGo = new GameObject("Main Camera");
            camGo.tag = "MainCamera";
            var cam = camGo.AddComponent<Camera>();
            cam.nearClipPlane = 0.2f;
            cam.farClipPlane = 2000f;
            cam.allowHDR = true;
            cam.allowMSAA = true;
            var camData = cam.GetUniversalAdditionalCameraData();
            camData.renderPostProcessing = true;
            camData.dithering = true;
            camGo.AddComponent<AudioListener>();
            var follow = camGo.AddComponent<ThirdPersonCamera>();
            follow.target = player.transform;
            follow.input = reader;
            camGo.transform.position = position + new Vector3(0f, 2.5f, -6f);
            return player;
        }
    }
}

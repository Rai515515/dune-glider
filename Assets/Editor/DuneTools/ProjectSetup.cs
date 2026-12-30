// Sets project-wide settings from code, so nobody edits ProjectSettings/*.asset by hand.
// Runs inside RebuildAll (cloud builds, or menu DuneTools > Rebuild Everything). Safe to run again.
using UnityEditor;
using UnityEditor.Build;
using UnityEngine;
using UnityEngine.Rendering.Universal;

namespace DuneTools
{
    public static class ProjectSetup
    {
        [MenuItem("DuneTools/Apply Project Settings")]
        public static void Run()
        {
            // Names (working name; change when the final name is chosen)
            PlayerSettings.companyName = "RahulGames";
            PlayerSettings.productName = "DuneGlider";

            // Realistic look needs linear colour space
            PlayerSettings.colorSpace = ColorSpace.Linear;

            // Keep everything as readable text + visible .meta files (good for git)
            EditorSettings.serializationMode = SerializationMode.ForceText;
            VersionControlSettings.mode = "Visible Meta Files";

            // Android (release target, later)
            PlayerSettings.SetApplicationIdentifier(NamedBuildTarget.Android, "com.rahulgames.duneglider");
            // IL2CPP turns C# into machine code: faster on phones and much harder to reverse-engineer.
            PlayerSettings.SetScriptingBackend(NamedBuildTarget.Android, ScriptingImplementation.IL2CPP);
            PlayerSettings.Android.targetArchitectures = AndroidArchitecture.ARM64;
            PlayerSettings.Android.minSdkVersion = (AndroidSdkVersions)26; // Android 8.0

            // Linux (test target)
            PlayerSettings.SetApplicationIdentifier(NamedBuildTarget.Standalone, "com.rahulgames.duneglider");

            // Browser build: GitHub Pages cannot label compressed files, so let the page unpack them itself
            PlayerSettings.WebGL.compressionFormat = WebGLCompressionFormat.Gzip;
            PlayerSettings.WebGL.decompressionFallback = true;
            PlayerSettings.WebGL.template = "PROJECT:Dune";   // T81: our own loading page (Assets/WebGLTemplates/Dune)
            PlayerSettings.SplashScreen.show = false;          // the title screen follows the loading page directly
            PlayerSettings.SplashScreen.backgroundColor = new Color(0.07f, 0.08f, 0.16f);

            // Shorter shadows on phones keep the frame rate up; PC gets a sharper, longer shadow map (T45).
            for (int i = 0; i < QualitySettings.names.Length; i++)
            {
                var asset = QualitySettings.GetRenderPipelineAssetAt(i) as UniversalRenderPipelineAsset;
                if (asset == null) continue;
                bool mobile = QualitySettings.names[i].Contains("Mobile");
                asset.shadowDistance = mobile ? 80f : 150f;
                asset.mainLightShadowmapResolution = mobile ? 1024 : 4096;
                asset.renderScale = mobile ? 0.8f : 1f;
                EditorUtility.SetDirty(asset);
                Debug.Log("[DuneTools] quality " + QualitySettings.names[i] + " shadowDistance=" + asset.shadowDistance +
                          " shadowmap=" + asset.mainLightShadowmapResolution +
                          " renderScale=" + asset.renderScale);
            }

            AssetDatabase.SaveAssets();
            Debug.Log("[DuneTools] PROJECT SETUP OK");
        }
    }
}

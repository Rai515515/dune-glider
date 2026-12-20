// T42: imports the Quaternius Universal Animation Library FBX files as Humanoid so their clips retarget
// onto Sora and every NPC (all Humanoid after T41). Logs every clip name found.
#if UNITY_EDITOR
using System.Linq;
using UnityEditor;
using UnityEngine;

namespace DuneTools
{
    public class UalImport : AssetPostprocessor
    {
        public const string Root = "Assets/ThirdParty/Quaternius";
        public const string Ual1Fbx = Root + "/UAL1/AnimationLibrary_Unity_Standard.fbx";
        public const string Ual2Fbx = Root + "/UAL2/UAL2_Standard.fbx";

        static bool IsUal(string path)
        {
            return path.Replace('\\', '/').StartsWith(Root + "/");
        }

        void OnPreprocessModel()
        {
            if (!IsUal(assetPath)) return;
            ApplyHumanoid((ModelImporter)assetImporter);
        }

        static void ApplyHumanoid(ModelImporter mi)
        {
            mi.animationType = ModelImporterAnimationType.Human;
            mi.avatarSetup = ModelImporterAvatarSetup.CreateFromThisModel;
            mi.importAnimation = true;
            mi.importBlendShapes = false;
            mi.materialImportMode = ModelImporterMaterialImportMode.None;
        }

        // Reimports both libraries as Humanoid if needed, logs every clip name and returns the clip count.
        public static int EnsureImported()
        {
            int total = 0;
            foreach (var path in new[] { Ual1Fbx, Ual2Fbx })
            {
                if (AssetDatabase.LoadAssetAtPath<GameObject>(path) == null)
                {
                    Debug.LogError("[UAL] missing file " + path);
                    continue;
                }
                var mi = AssetImporter.GetAtPath(path) as ModelImporter;
                if (mi == null) continue;
                if (mi.animationType != ModelImporterAnimationType.Human ||
                    mi.avatarSetup != ModelImporterAvatarSetup.CreateFromThisModel ||
                    !mi.importAnimation)
                {
                    ApplyHumanoid(mi);
                    mi.SaveAndReimport();
                    Debug.Log("[UAL] Humanoid reimport " + path);
                }
                var avatar = AssetDatabase.LoadAllAssetsAtPath(path).OfType<Avatar>().FirstOrDefault();
                var clips = AssetDatabase.LoadAllAssetsAtPath(path).OfType<AnimationClip>()
                    .Where(c => !c.name.StartsWith("__preview__")).OrderBy(c => c.name).ToList();
                total += clips.Count;
                Debug.Log("[UAL] " + path + " animationType=" + mi.animationType +
                          " avatar=" + (avatar != null) + " clips=" + clips.Count);
                foreach (var c in clips) Debug.Log("[UAL] clip " + path + " | " + c.name);
            }
            return total;
        }
    }
}
#endif

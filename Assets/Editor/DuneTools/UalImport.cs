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
            var mi = (ModelImporter)assetImporter;
            ApplyHumanoid(mi);
            ForceLoop(mi);
        }

        // T43 item 4: UAL clips imported with loopTime=false stopped at their last frame,
        // which froze idle/walk/run/talk sequences. Force every clip to loop.
        void OnPreprocessAnimation()
        {
            if (!IsUal(assetPath)) return;
            ForceLoop((ModelImporter)assetImporter);
        }

        static void ApplyHumanoid(ModelImporter mi)
        {
            mi.animationType = ModelImporterAnimationType.Human;
            mi.avatarSetup = ModelImporterAvatarSetup.CreateFromThisModel;
            mi.importAnimation = true;
            mi.importBlendShapes = false;
            mi.materialImportMode = ModelImporterMaterialImportMode.None;
            ForceLoop(mi);
        }

        static void ForceLoop(ModelImporter mi)
        {
            var clips = mi.defaultClipAnimations;
            if (clips == null || clips.Length == 0) return;
            bool changed = false;
            for (int i = 0; i < clips.Length; i++)
            {
                if (clips[i].loopTime) continue;
                clips[i].loopTime = true;
                changed = true;
            }
            if (changed) mi.clipAnimations = clips;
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
                var existingClips = AssetDatabase.LoadAllAssetsAtPath(path).OfType<AnimationClip>()
                    .Where(c => !c.name.StartsWith("__preview__")).ToList();
                bool loopOk = existingClips.Count > 0;
                foreach (var c in existingClips)
                    if (!AnimationUtility.GetAnimationClipSettings(c).loopTime) { loopOk = false; break; }
                if (mi.animationType != ModelImporterAnimationType.Human ||
                    mi.avatarSetup != ModelImporterAvatarSetup.CreateFromThisModel ||
                    !mi.importAnimation || !loopOk)
                {
                    ApplyHumanoid(mi);
                    mi.SaveAndReimport();
                    Debug.Log("[UAL] Humanoid/loop reimport " + path + " (loopOk was " + loopOk + ")");
                }
                var avatar = AssetDatabase.LoadAllAssetsAtPath(path).OfType<Avatar>().FirstOrDefault();
                var clips = AssetDatabase.LoadAllAssetsAtPath(path).OfType<AnimationClip>()
                    .Where(c => !c.name.StartsWith("__preview__")).OrderBy(c => c.name).ToList();
                total += clips.Count;
                bool allLoop = clips.Count > 0;
                foreach (var c in clips)
                    if (!AnimationUtility.GetAnimationClipSettings(c).loopTime) { allLoop = false; break; }
                Debug.Log("[UAL] " + path + " animationType=" + mi.animationType +
                          " avatar=" + (avatar != null) + " clips=" + clips.Count + " allLoop=" + allLoop);
                foreach (var c in clips) Debug.Log("[UAL] clip " + path + " | " + c.name +
                    " loop=" + AnimationUtility.GetAnimationClipSettings(c).loopTime);
            }
            return total;
        }
    }
}
#endif

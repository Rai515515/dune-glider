// T49: report lines for LOD usage and the active quality settings.
using System.Collections.Generic;
using DuneGlider.World;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace DuneGlider.UI
{
    public static class PhotoTourPerfReport
    {
        public static void AppendReport(System.Text.StringBuilder sb)
        {
            int groups = 0, levels = 0, lodRenderers = 0, artLods = 0, artLodRenderers = 0;
            foreach (var root in SceneManager.GetActiveScene().GetRootGameObjects())
            {
                foreach (var g in root.GetComponentsInChildren<LODGroup>(true))
                {
                    groups++;
                    var lods = g.GetLODs();
                    levels += lods.Length;
                    foreach (var l in lods) lodRenderers += l.renderers != null ? l.renderers.Length : 0;
                }
                foreach (var a in root.GetComponentsInChildren<ArtLod>(true))
                {
                    artLods++;
                    if (a.renderers != null) artLodRenderers += a.renderers.Length;
                }
            }
            bool lodOk = groups + artLods > 0 && QualitySettings.maximumLODLevel == 0;
            sb.AppendLine("LODs and quality (T49):");
            sb.AppendLine("T49 LODs: importedLODGroups=" + groups + " levels=" + levels +
                          " lodRenderers=" + lodRenderers + " fallbackArtLods=" + artLods +
                          " fallbackRenderers=" + artLodRenderers + " maxLODLevel=" +
                          QualitySettings.maximumLODLevel + " lodBias=" + QualitySettings.lodBias +
                          " -> " + (lodOk ? "PASS" : "FAIL"));
            var asset = QualitySettings.GetRenderPipelineAssetAt(QualitySettings.GetQualityLevel());
            string rp = asset != null ? asset.name : "none";
            sb.AppendLine("T49 quality: level=" + QualitySettings.GetQualityLevel() + " (" +
                          QualitySettings.names[QualitySettings.GetQualityLevel()] + ") pipeline=" + rp +
                          " vSync=" + QualitySettings.vSyncCount + " targetFps=" + Application.targetFrameRate +
                          " antiAliasing=" + QualitySettings.antiAliasing + " mobile=" +
                          Application.isMobilePlatform + " mobileQualityLevel=" + PlatformQuality.MobileLevel +
                          " pcQualityLevel=" + PlatformQuality.PcLevel);
        }
    }
}

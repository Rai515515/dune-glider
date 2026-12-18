// Dune Glider - art_v3 importer (Unity 6, URP). Put in Assets/Editor/. Menu: Dune > Art v3 > Setup Materials
// For every texture set named <Prefix>_Albedo/_Normal/_MetallicSmoothness/_Occlusion under the selected folder
// it creates a URP Lit material M_<Prefix> next to the textures and wires the maps.
// Names containing "Hair" get alpha clipping; "Cloth" and "Hair" render both faces.
// FBX files named Sora*.fbx / NPC_*.fbx are set to Humanoid rig. NOT TESTED INSIDE UNITY (written without an editor).
#if UNITY_EDITOR
using UnityEditor;
using UnityEngine;
using System.IO;
using System.Linq;

public class ArtV3Import : AssetPostprocessor
{
    static bool IsArtV3(string path) { return path.Contains("art_v3") || path.Contains("ArtV3"); }

    void OnPreprocessModel()
    {
        var name = Path.GetFileNameWithoutExtension(assetPath);
        if (!IsArtV3(assetPath)) return;
        var mi = (ModelImporter)assetImporter;
        mi.materialImportMode = ModelImporterMaterialImportMode.None;
        if (name.StartsWith("Sora") || name.StartsWith("NPC_"))
        {
            mi.animationType = ModelImporterAnimationType.Human;
            mi.avatarSetup = ModelImporterAvatarSetup.CreateFromThisModel;
            mi.importBlendShapes = true;
        }
    }

    void OnPreprocessTexture()
    {
        if (!IsArtV3(assetPath)) return;
        var ti = (TextureImporter)assetImporter;
        var n = Path.GetFileNameWithoutExtension(assetPath);
        if (n.EndsWith("_Normal")) ti.textureType = TextureImporterType.NormalMap;
        if (n.EndsWith("_MetallicSmoothness") || n.EndsWith("_Occlusion") || n.EndsWith("_Normal")) ti.sRGBTexture = false;
        if (n.EndsWith("_Albedo")) ti.alphaIsTransparency = n.Contains("Hair");
        ti.maxTextureSize = 2048;
    }

    [MenuItem("Dune/Art v3/Setup Materials In Selected Folder")]
    static void Setup()
    {
        string folder = AssetDatabase.GetAssetPath(Selection.activeObject);
        if (string.IsNullOrEmpty(folder) || !AssetDatabase.IsValidFolder(folder)) { Debug.LogError("Select a folder"); return; }
        var lit = Shader.Find("Universal Render Pipeline/Lit");
        var albedos = AssetDatabase.FindAssets("t:Texture2D", new[] { folder })
            .Select(AssetDatabase.GUIDToAssetPath).Where(p => p.EndsWith("_Albedo.png")).ToList();
        foreach (var a in albedos)
        {
            string dir = Path.GetDirectoryName(a).Replace('\\', '/');
            string prefix = Path.GetFileNameWithoutExtension(a).Replace("_Albedo", "");
            string mpath = dir + "/M_" + prefix + ".mat";
            var m = AssetDatabase.LoadAssetAtPath<Material>(mpath);
            if (m == null) { m = new Material(lit); AssetDatabase.CreateAsset(m, mpath); }
            T(m, "_BaseMap", dir + "/" + prefix + "_Albedo.png");
            if (T(m, "_BumpMap", dir + "/" + prefix + "_Normal.png")) m.EnableKeyword("_NORMALMAP");
            if (T(m, "_MetallicGlossMap", dir + "/" + prefix + "_MetallicSmoothness.png")) { m.EnableKeyword("_METALLICSPECGLOSSMAP"); m.SetFloat("_Smoothness", 1f); }
            if (T(m, "_OcclusionMap", dir + "/" + prefix + "_Occlusion.png")) m.EnableKeyword("_OCCLUSIONMAP");
            if (prefix.Contains("Hair")) { m.SetFloat("_AlphaClip", 1); m.SetFloat("_Cutoff", 0.4f); m.EnableKeyword("_ALPHATEST_ON"); }
            if (prefix.Contains("Hair") || prefix.Contains("Cloth")) m.SetFloat("_Cull", 0);
            EditorUtility.SetDirty(m);
            Debug.Log("art_v3 material: " + mpath);
        }
        AssetDatabase.SaveAssets();
    }

    static bool T(Material m, string prop, string path)
    {
        var t = AssetDatabase.LoadAssetAtPath<Texture2D>(path);
        if (t == null) return false;
        m.SetTexture(prop, t); return true;
    }
}
#endif

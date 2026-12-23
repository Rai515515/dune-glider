// Dune Glider - art_v3 importer (Unity 6, URP). Put in Assets/Editor/. Menu: Dune > Art v3 > Setup Materials
// For every texture set named <Prefix>_Albedo/_Normal/_MetallicSmoothness/_Occlusion under the folder
// it creates a URP Lit material M_<Prefix> next to the textures and wires the maps.
// Names containing "Hair" get alpha clipping; "Cloth" and "Hair" render both faces.
// Character FBX files under sora/ and npc_*/ are set to Humanoid rig (Create From This Model).
#if UNITY_EDITOR
using UnityEditor;
using UnityEngine;
using System.IO;
using System.Linq;
using DuneGlider.World;

public class ArtV3Import : AssetPostprocessor
{
    public const string ArtRoot = "Assets/Art/ArtV3";
    // T43 item 1: the old occlusion maps for the diagnosis shots tex_A..E are copied here so the
    // runtime photo tour can rebuild the pre-fix material for Sora and a city wall.
    public const string DiagFolder = "Assets/Generated/Resources/ArtV3Diag";

    static bool IsArtV3(string path) { return path.Contains("art_v3") || path.Contains("ArtV3"); }

    static bool IsCharacterModel(string path)
    {
        string p = path.Replace('\\', '/');
        return p.Contains("/sora/") || p.Contains("/npc_");
    }

    // T50: bumping this makes a cached cloud Library reimport the art with the new rules.
    public override uint GetVersion() { return 4; }

    void OnPreprocessModel()
    {
        var name = Path.GetFileNameWithoutExtension(assetPath);
        if (!IsArtV3(assetPath)) return;
        var mi = (ModelImporter)assetImporter;
        mi.materialImportMode = ModelImporterMaterialImportMode.None;
        if (ArtRules.IsCreatureOrFx(assetPath))
        {
            mi.animationType = ModelImporterAnimationType.Generic;
        }
        else if (IsCharacterModel(assetPath) || name.StartsWith("Sora") || name.StartsWith("NPC_"))
        {
            mi.animationType = ModelImporterAnimationType.Human;
            mi.avatarSetup = ModelImporterAvatarSetup.CreateFromThisModel;
            mi.importBlendShapes = true;
        }
    }

    void OnPreprocessAnimation()
    {
        if (!IsArtV3(assetPath) || !(ArtRules.IsCreatureOrFx(assetPath) || assetPath.EndsWith("Sora_BoardClips.fbx"))) return;
        var mi = (ModelImporter)assetImporter;
        var clips = mi.defaultClipAnimations;
        foreach (var clip in clips) clip.loopTime = ArtRules.IsLoopClip(clip.name);
        mi.clipAnimations = clips;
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
        // T50: keep hair cards from thinning out at distance.
        if (n.Contains("Hair") && n.EndsWith("_Albedo"))
        {
            ti.mipMapsPreserveCoverage = true;
            ti.alphaTestReferenceValue = 0.4f;
        }
        ShrinkForWebAndPhone(ti, n);
    }

    // T65: the web page was a 313 MB download. Browser and phone builds get half-size, tightly packed
    // pictures (quarter size for the shine maps and eyes); the PC build keeps full quality.
    static void ShrinkForWebAndPhone(TextureImporter ti, string name)
    {
        bool minor = name.EndsWith("_MetallicSmoothness") || name.EndsWith("_Occlusion") || name.Contains("_Eye_");
        int size = minor ? 512 : 1024;
        bool needsAlpha = !(name.EndsWith("_Albedo") && !name.Contains("Hair"));   // shine, bumps and hair use alpha
        ti.SetPlatformTextureSettings(new TextureImporterPlatformSettings
        {
            name = "WebGL", overridden = true, maxTextureSize = size,
            format = needsAlpha ? TextureImporterFormat.DXT5Crunched : TextureImporterFormat.DXT1Crunched,
            compressionQuality = 50
        });
        ti.SetPlatformTextureSettings(new TextureImporterPlatformSettings
        {
            name = "Android", overridden = true, maxTextureSize = size,
            format = TextureImporterFormat.ASTC_6x6, compressionQuality = 50
        });
    }

    // Applies and reimports all character models so a cached Library cannot keep an old Generic rig.
    // Returns the number of character models that have an Avatar after import.
    public static int EnsureModelsImported()
    {
        int withAvatar = 0;
        foreach (var guid in AssetDatabase.FindAssets("t:Model", new[] { ArtRoot }))
        {
            string path = AssetDatabase.GUIDToAssetPath(guid).Replace('\\', '/');
            var mi = AssetImporter.GetAtPath(path) as ModelImporter;
            if (mi == null) continue;
            bool changed = false;
            if (mi.materialImportMode != ModelImporterMaterialImportMode.None)
            {
                mi.materialImportMode = ModelImporterMaterialImportMode.None;
                changed = true;
            }
            bool character = IsCharacterModel(path);
            if (character)
            {
                if (mi.animationType != ModelImporterAnimationType.Human)
                {
                    mi.animationType = ModelImporterAnimationType.Human;
                    changed = true;
                }
                if (mi.avatarSetup != ModelImporterAvatarSetup.CreateFromThisModel)
                {
                    mi.avatarSetup = ModelImporterAvatarSetup.CreateFromThisModel;
                    changed = true;
                }
                if (!mi.importBlendShapes)
                {
                    mi.importBlendShapes = true;
                    changed = true;
                }
                if (changed)
                {
                    AssetDatabase.ImportAsset(path, ImportAssetOptions.ForceUpdate);
                    mi = AssetImporter.GetAtPath(path) as ModelImporter;
                    Debug.Log("art_v3 import: Humanoid reimport " + path);
                }
                bool hasAvatar = AssetDatabase.LoadAllAssetsAtPath(path).OfType<Avatar>().Any();
                if (hasAvatar) withAvatar++;
                Debug.Log("art_v3 import: " + path + " animationType=" +
                          (mi != null ? mi.animationType.ToString() : "?") + " avatar=" + hasAvatar);
            }
            else if (changed)
            {
                AssetDatabase.ImportAsset(path, ImportAssetOptions.ForceUpdate);
            }
        }
        return withAvatar;
    }

    [MenuItem("Dune/Art v3/Setup Materials In Selected Folder")]
    static void Setup()
    {
        string folder = AssetDatabase.GetAssetPath(Selection.activeObject);
        if (string.IsNullOrEmpty(folder) || !AssetDatabase.IsValidFolder(folder)) { Debug.LogError("Select a folder"); return; }
        SetupFolder(folder);
    }

    // Creates/updates all M_<Prefix>.mat materials under folder (recursive). No Selection needed.
    public static int SetupFolder(string folder)
    {
        if (string.IsNullOrEmpty(folder) || !AssetDatabase.IsValidFolder(folder))
        {
            Debug.LogError("[ArtV3Import] folder not found: " + folder);
            return 0;
        }
        int count = 0;
        var lit = Shader.Find("Universal Render Pipeline/Lit");
        if (lit == null) { Debug.LogError("[ArtV3Import] URP Lit shader not found"); return 0; }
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
            // T43: every *_Occlusion.png in art_v3 is a noisy greyscale map (periwinkle background with
            // raster noise inside the UV islands), which renders as black blotches on clothes/walls/domes.
            // Do not wire occlusion maps for any art_v3 material; clear leftovers from older materials too.
            m.SetTexture("_OcclusionMap", null);
            m.SetFloat("_OcclusionStrength", 0f);
            m.DisableKeyword("_OCCLUSIONMAP");
            if (prefix.Contains("Hair")) { m.SetFloat("_AlphaClip", 1); m.SetFloat("_Cutoff", 0.4f); m.EnableKeyword("_ALPHATEST_ON"); }
            if (prefix.Contains("Hair") || prefix.Contains("Cloth")) m.SetFloat("_Cull", 0);
            if (prefix == "Sora_Cloth" || prefix == "Sora_Gear" || prefix == "Sora_Skin" || prefix == "WallSegment")
                CopyDiagTexture(dir + "/" + prefix + "_Occlusion.png", prefix + "_Occlusion.png");
            EditorUtility.SetDirty(m);
            count++;
            Debug.Log("art_v3 material: " + mpath);
        }
        AssetDatabase.SaveAssets();
        return count;
    }

    static void CopyDiagTexture(string source, string file)
    {
        if (!File.Exists(source)) return;
        // T65: only the photo tour on the PC build uses these; never ship them to browsers and phones.
        if (EditorUserBuildSettings.activeBuildTarget != BuildTarget.StandaloneLinux64) return;
        if (!AssetDatabase.IsValidFolder("Assets/Generated")) AssetDatabase.CreateFolder("Assets", "Generated");
        if (!AssetDatabase.IsValidFolder("Assets/Generated/Resources")) AssetDatabase.CreateFolder("Assets/Generated", "Resources");
        if (!AssetDatabase.IsValidFolder(DiagFolder)) AssetDatabase.CreateFolder("Assets/Generated/Resources", "ArtV3Diag");
        string target = DiagFolder + "/" + file;
        File.Copy(source, target, true);
        AssetDatabase.ImportAsset(target, ImportAssetOptions.ForceUpdate);
    }

    static bool T(Material m, string prop, string path)
    {
        var t = AssetDatabase.LoadAssetAtPath<Texture2D>(path);
        if (t == null) return false;
        m.SetTexture(prop, t); return true;
    }
}
#endif

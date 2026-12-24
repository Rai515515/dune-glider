// T81: how the interface pictures are read: full quality, sharp when drawn small, repeatable bands.
using System.IO;
using UnityEditor;
using UnityEngine;

public class UiImport : AssetPostprocessor
{
    public const string Root = "Assets/Art/Ui/";

    public override uint GetVersion() { return 1; }

    void OnPreprocessTexture()
    {
        if (assetPath.Replace('\\', '/').StartsWith(Root)) Apply((TextureImporter)assetImporter, assetPath);
    }

    static void Apply(TextureImporter ti, string path)
    {
        string n = Path.GetFileNameWithoutExtension(path);
        bool frame = n == "panel" || n == "plate" || n == "edge";
        ti.textureType = TextureImporterType.Default;
        ti.sRGBTexture = true;
        ti.alphaSource = TextureImporterAlphaSource.FromInput;
        ti.alphaIsTransparency = false;                 // the pictures already carry colour past their edges
        ti.npotScale = TextureImporterNPOTScale.None;
        ti.mipmapEnabled = !frame;
        ti.filterMode = frame ? FilterMode.Bilinear : FilterMode.Trilinear;
        ti.wrapMode = n == "kilim" || n == "teeth" || n == "tape" ? TextureWrapMode.Repeat : TextureWrapMode.Clamp;
        ti.maxTextureSize = 2048;
        ti.textureCompression = TextureImporterCompression.Uncompressed;
    }

    // A cached cloud Library must not keep an older reading of the files. Returns how many pictures there are.
    public static int EnsureImported()
    {
        int count = 0;
        foreach (var guid in AssetDatabase.FindAssets("t:Texture2D", new[] { "Assets/Art/Ui" }))
        {
            string path = AssetDatabase.GUIDToAssetPath(guid);
            var ti = AssetImporter.GetAtPath(path) as TextureImporter;
            if (ti == null) continue;
            count++;
            if (ti.npotScale == TextureImporterNPOTScale.None && ti.textureCompression == TextureImporterCompression.Uncompressed) continue;
            Apply(ti, path);
            ti.SaveAndReimport();
        }
        Debug.Log("[DuneTools] UI pictures: " + count + ", letters: " +
                  (Resources.Load<Font>("Ui/Head") != null && Resources.Load<Font>("Ui/Body") != null && Resources.Load<Font>("Ui/BodyBold") != null ? "OK" : "MISSING"));
        return count;
    }
}

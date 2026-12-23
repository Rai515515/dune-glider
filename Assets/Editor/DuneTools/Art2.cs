// T53-T55: optional new art. A file is used if it exists; if not, the game stays as it was.
using System.Collections.Generic;
using System.Linq;
using UnityEditor;
using UnityEngine;

namespace DuneTools
{
    public static class Art2
    {
        public const string Worm = ArtLookup.Root + "creature_worm/fbx/Sandworm.fbx";
        public const string SandBurst = ArtLookup.Root + "fx_worm/fbx/SandBurst.fbx";
        public const string SandRidge = ArtLookup.Root + "fx_worm/fbx/SandRidge.fbx";
        public const string DesertBird = ArtLookup.Root + "creature_bird/fbx/DesertBird.fbx";
        public const string SafeRock = ArtLookup.Root + "env_saferock/fbx/SafeRockShelf.fbx";
        public const string Guild = ArtLookup.Root + "env_guild/fbx/";
        public const string BoardClips = ArtLookup.Root + "sora/fbx/Sora_BoardClips.fbx";

        public static bool Has(string path)
        {
            bool found = AssetDatabase.LoadAssetAtPath<GameObject>(path) != null;
            Debug.Log("[Art2] " + (found ? "using " : "missing ") + path);
            return found;
        }

        // Spawns the model with its materials, or returns null when the file is not there yet.
        public static GameObject TrySpawn(string path, string name, Transform parent)
        {
            if (!Has(path)) return null;
            var go = ArtLookup.Spawn(path, PrimitiveType.Cube, Vector3.one, Color.grey, name);
            if (parent != null) go.transform.SetParent(parent, false);
            return go;
        }

        // The model itself plus its "B" and "C" versions, when those files exist.
        public static List<string> Variants(string path)
        {
            var list = new List<string> { path };
            string stem = path.Substring(0, path.Length - ".fbx".Length);
            foreach (var letter in new[] { "B", "C" })
                if (Has(stem + letter + ".fbx")) list.Add(stem + letter + ".fbx");
            return list;
        }

        // All clips in a model, by simple name ("Rig|Breach" -> "Breach").
        public static Dictionary<string, AnimationClip> Clips(string path)
        {
            var map = new Dictionary<string, AnimationClip>();
            foreach (var clip in AssetDatabase.LoadAllAssetsAtPath(path).OfType<AnimationClip>())
            {
                if (clip.name.StartsWith("__preview__")) continue;
                map[clip.name.Substring(clip.name.LastIndexOf('|') + 1)] = clip;
            }
            Debug.Log("[Art2] clips in " + path + ": " +
                      string.Join(", ", map.Select(c => c.Key + " " + c.Value.length.ToString("0.00") + "s")));
            return map;
        }
    }
}

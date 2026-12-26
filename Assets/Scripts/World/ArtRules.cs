// T50: pure name and grounding rules for the Duet art packs (shared texture sets, pivots,
// material picking, looping clips, collider files). Used by the editor importers; covered by ArtRulesTests.
using System;
using System.Collections.Generic;
using System.Text.RegularExpressions;

namespace DuneGlider.World
{
    public static class ArtRules
    {
        // Texture sets shared by many models. New meshes are named <Set>_<Model>_LOD<n>.
        public static readonly string[] SharedSets =
        {
            "CityPlasterA", "CityPlasterB", "CityPlasterC", "CityWood", "CityCloth", "CityProps",
            "CampCloth", "CampProps", "RockStrata", "RockTop", "PalmBark", "PalmHair", "SandGround",
            "OasisProps", "HomePlaster", "HomeProps", "HomeCloth", "ItemsA", "ItemsB"
        };

        static readonly int[] VariantMix = { 0, 1, 2, 0, 2, 1, 2, 0, 1, 0, 1, 2, 1, 0, 2 };

        public const string ColliderSuffix = "_Collider";

        public static string StripLod(string meshName)
        {
            return Regex.Replace(meshName ?? "", @"_LOD\d+$", "");
        }

        // The shared set a mesh uses, or null for an old-style mesh.
        public static string SharedSetOf(string meshName)
        {
            string name = StripLod(meshName);
            foreach (var set in SharedSets)
                if (name == set || name.StartsWith(set + "_", StringComparison.Ordinal)) return set;
            return null;
        }

        // Material name (M_<Prefix>) for a mesh, chosen from the names that exist, or null.
        public static string PickMaterial(ICollection<string> materials, string fbxBase, string meshName)
        {
            string set = SharedSetOf(meshName);
            if (set != null) return materials.Contains("M_" + set) ? "M_" + set : null;

            string mesh = StripLod(meshName);
            if (materials.Contains("M_" + fbxBase)) return "M_" + fbxBase;
            if (materials.Contains("M_" + mesh)) return "M_" + mesh;
            if (mesh.EndsWith("_L") || mesh.EndsWith("_R"))
            {
                string side = "M_" + mesh.Substring(0, mesh.Length - 2);
                if (materials.Contains(side)) return side;
            }
            string best = null;
            foreach (var key in materials)
            {
                string prefix = key.StartsWith("M_") ? key.Substring(2) : key;
                if (mesh.StartsWith(prefix, StringComparison.Ordinal) && (best == null || key.Length > best.Length))
                    best = key;
            }
            return best;
        }

        // New models reach about 0.5 m below their pivot on purpose, so their pivot goes on the ground.
        // Old models keep the lowest-point rule. minOffsetY is the lowest point relative to the pivot.
        public static float RootY(bool pivotOnGround, float ground, float minOffsetY, float lift)
        {
            return pivotOnGround ? ground : ground - minOffsetY + lift;
        }

        public static bool IsLoopClip(string clipName)
        {
            if (string.IsNullOrEmpty(clipName)) return false;
            string n = clipName.Substring(clipName.LastIndexOf('|') + 1);
            return n.EndsWith("_Loop", StringComparison.Ordinal) ||
                   n == "Idle" || n == "Walk" || n == "Trot" || n == "Run" || n == "Hop" || n == "Bask" ||
                   n == "Dart" || n == "Sit_Idle" || n == "Listen" || n == "Freeze";
        }

        // Fixed, uneven-looking mix of model versions: the same slot always gets the same version.
        public static int VariantIndex(int slot, int count)
        {
            return count <= 1 ? 0 : VariantMix[Math.Abs(slot) % VariantMix.Length] % count;
        }

        public static bool IsCreatureOrFx(string path)
        {
            string p = (path ?? "").Replace('\\', '/');
            return p.Contains("/creature_") || p.Contains("/fx_");
        }

        public static string ColliderPath(string fbxPath)
        {
            return fbxPath.Substring(0, fbxPath.Length - ".fbx".Length) + ColliderSuffix + ".fbx";
        }
    }
}

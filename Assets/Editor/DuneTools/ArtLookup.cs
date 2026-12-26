// Finds art model files (from art_v3) and places them, or a coloured placeholder when art is missing.
// T41: assigns the generated M_<Prefix> materials to every renderer of a spawned art model.
using System.Collections.Generic;
using System.Text.RegularExpressions;
using DuneGlider.World;
using UnityEditor;
using UnityEngine;

namespace DuneTools
{
    public static class ArtLookup
    {
        public const string Root = "Assets/Art/ArtV3/";

        // Characters (paths match the real art_v3 files).
        public const string Sora = Root + "sora/fbx/Sora.fbx";
        public const string Board = Root + "board/fbx/SandBoard.fbx";
        public const string RebelLeader = Root + "npc_rebel_leader/fbx/RebelLeader.fbx";
        public const string GuildMaster = Root + "npc_guild_master/fbx/GuildMaster.fbx";
        public const string GearSeller = Root + "npc_gear_seller/fbx/GearSeller.fbx";
        public const string FoodSeller = Root + "npc_food_seller/fbx/FoodSeller.fbx";
        public const string CityGuard = Root + "npc_city_guard/fbx/CityGuard.fbx";
        public const string Villager = Root + "npc_villager/fbx/Villager.fbx";

        // City pieces.
        public const string CityWall = Root + "env_city/fbx/WallSegment.fbx";
        public const string CityGate = Root + "env_city/fbx/GateTower.fbx";
        public const string CityHouse = Root + "env_city/fbx/HouseSmall.fbx";
        public const string CityHouseTwoStorey = Root + "env_city/fbx/HouseTall.fbx";
        public const string MarketStall = Root + "env_city/fbx/MarketStall.fbx";
        public const string GuildHall = Root + "env_city/fbx/DomeHall.fbx";

        // Tents and camp pieces.
        public const string Tent = Root + "env_camp/fbx/CheckpointTent.fbx";
        public const string RebelTent = Root + "env_camp/fbx/RebelTent.fbx";
        public const string Campfire = Root + "env_camp/fbx/Campfire.fbx";
        public const string Banner = Root + "env_camp/fbx/Banner.fbx";
        public const string SupplyPile = Root + "env_camp/fbx/SupplyPile.fbx";
        public const string WindScreen = Root + "env_camp/fbx/WindScreen.fbx";

        // Home pieces.
        public const string HomeDome = Root + "env_home/fbx/DuneHome.fbx";
        public const string BoardRack = Root + "env_home/fbx/HomeYard.fbx";
        public const string SandDrift = Root + "env_home/fbx/SandDrift.fbx";

        // Oasis pieces.
        public const string OasisWater = Root + "env_oasis/fbx/PoolWater.fbx";
        public const string PoolBank = Root + "env_oasis/fbx/PoolBank.fbx";
        public const string PalmTall = Root + "env_oasis/fbx/PalmTall.fbx";
        public const string PalmLeaning = Root + "env_oasis/fbx/PalmLeaning.fbx";
        public const string PalmYoung = Root + "env_oasis/fbx/PalmYoung.fbx";
        public const string Well = Root + "env_oasis/fbx/Well.fbx";
        public const string ReedClump = Root + "env_oasis/fbx/ReedClump.fbx";
        public const string GrassTuft = Root + "env_oasis/fbx/GrassTuft.fbx";

        // Rocks.
        public const string Rock = Root + "env_rocks/fbx/Rock_BoulderA.fbx";
        public const string RockBoulderB = Root + "env_rocks/fbx/Rock_BoulderB.fbx";
        public const string RockSlab = Root + "env_rocks/fbx/Rock_Slab.fbx";
        public const string RockPillar = Root + "env_rocks/fbx/Rock_Pillar.fbx";
        public const string RockArch = Root + "env_rocks/fbx/Rock_Arch.fbx";
        public const string RockCliffChunk = Root + "env_rocks/fbx/Rock_CliffChunk.fbx";

        // Loads the art file if it exists; otherwise builds a coloured primitive. Always logs which one.
        public static GameObject Spawn(string artPath, PrimitiveType fallback, Vector3 fallbackScale, Color colour, string name)
        {
            var asset = AssetDatabase.LoadAssetAtPath<GameObject>(artPath);
            if (asset != null)
            {
                var art = (GameObject)PrefabUtility.InstantiatePrefab(asset);
                art.name = name;
                ApplyArtMaterials(art, artPath);
                EnsureLods(art);
                AddColliderModel(art, artPath);
                Debug.Log("[ArtLookup] ART " + artPath);
                return art;
            }

            TestSceneBuilder.EnsureFolder(DesertTerrainBuilder.Folder);
            string matName = "ArtLookup_" + name;
            string matPath = DesertTerrainBuilder.Folder + "/" + matName + ".mat";
            var material = AssetDatabase.LoadAssetAtPath<Material>(matPath);
            if (material == null)
                material = SceneCommon.Lit(DesertTerrainBuilder.Folder, matName, colour);
            var go = SceneCommon.Shape(fallback, name, material, false);
            go.transform.localScale = fallbackScale;
            Debug.Log("[ArtLookup] PLACEHOLDER " + artPath);
            return go;
        }

        // Walks every renderer (LODs and body parts) and sets the matching M_ material from the
        // texture folder next to the model's fbx folder. Model: <set>/fbx/<Name>.fbx -> <set>/textures/.
        static void ApplyArtMaterials(GameObject root, string artPath)
        {
            string norm = artPath.Replace('\\', '/');
            int fbxSlash = norm.LastIndexOf('/');
            if (fbxSlash <= 0) return;
            string fbxDir = norm.Substring(0, fbxSlash);
            string setDir = fbxDir.EndsWith("/fbx") ? fbxDir.Substring(0, fbxDir.Length - 4) : fbxDir;
            string texDir = setDir + "/textures";
            string fbxBase = System.IO.Path.GetFileNameWithoutExtension(norm);

            var mats = new Dictionary<string, Material>();
            foreach (var guid in AssetDatabase.FindAssets("t:Material", new[] { texDir }))
            {
                string mp = AssetDatabase.GUIDToAssetPath(guid).Replace('\\', '/');
                if (System.IO.Path.GetDirectoryName(mp).Replace('\\', '/') != texDir) continue;
                var mat = AssetDatabase.LoadAssetAtPath<Material>(mp);
                if (mat != null) mats[System.IO.Path.GetFileNameWithoutExtension(mp)] = mat;
            }
            // T50: a model may use a shared set that lives in another folder (e.g. guild pieces).
            foreach (var guid in AssetDatabase.FindAssets("t:Material", new[] { ArtV3Import.ArtRoot }))
            {
                string mp = AssetDatabase.GUIDToAssetPath(guid).Replace('\\', '/');
                string key = System.IO.Path.GetFileNameWithoutExtension(mp);
                if (mats.ContainsKey(key) || !key.StartsWith("M_") || ArtRules.SharedSetOf(key.Substring(2)) != key.Substring(2))
                    continue;
                var mat = AssetDatabase.LoadAssetAtPath<Material>(mp);
                if (mat != null) mats[key] = mat;
            }

            int renderers = 0, assigned = 0;
            foreach (var r in root.GetComponentsInChildren<Renderer>(true))
            {
                if (r is ParticleSystemRenderer || r is LineRenderer || r is TrailRenderer) continue;
                renderers++;
                Mesh mesh = null;
                if (r is SkinnedMeshRenderer smr) mesh = smr.sharedMesh;
                else
                {
                    var mf = r.GetComponent<MeshFilter>();
                    if (mf != null) mesh = mf.sharedMesh;
                }
                string meshBase = ArtRules.StripLod(mesh != null ? mesh.name : r.name);
                string picked = ArtRules.PickMaterial(mats.Keys, fbxBase, meshBase);
                Material mat = meshBase == "PoolWater_Well" ? TroughWater() : picked != null ? mats[picked] : null;
                if (mat == null)
                {
                    Debug.LogWarning("[ArtLookup] NO MATERIAL " + artPath + " renderer=" + r.name +
                                     " mesh=" + meshBase + " have=" + mats.Count + " in " + texDir);
                    continue;
                }
                int slots = mesh != null ? Mathf.Max(1, mesh.subMeshCount) : 1;
                var arr = new Material[slots];
                for (int i = 0; i < slots; i++) arr[i] = mat;
                r.sharedMaterials = arr;
                assigned++;
            }
            Debug.Log("[ArtLookup] materials " + assigned + "/" + renderers + " " + artPath);
        }

        // T86: the well's trough water comes without a texture set.
        static Material TroughWater()
        {
            const string path = DesertTerrainBuilder.Folder + "/TroughWater.mat";
            var water = AssetDatabase.LoadAssetAtPath<Material>(path);
            if (water != null) return water;
            TestSceneBuilder.EnsureFolder(DesertTerrainBuilder.Folder);
            water = SceneCommon.Lit(DesertTerrainBuilder.Folder, "TroughWater", new Color(0.10f, 0.27f, 0.32f));
            water.SetFloat("_Smoothness", 0.85f);
            EditorUtility.SetDirty(water);
            return water;
        }

        // T49: keep imported LODGroups enabled; if the model only has *_LODn renderers, add ArtLod.
        static void EnsureLods(GameObject root)
        {
            var groups = root.GetComponentsInChildren<LODGroup>(true);
            if (groups.Length > 0)
            {
                foreach (var g in groups) g.enabled = true;
                return;
            }
            var list = new List<Renderer>();
            var levels = new HashSet<int>();
            foreach (var r in root.GetComponentsInChildren<Renderer>(true))
            {
                if (r is ParticleSystemRenderer || r is LineRenderer || r is TrailRenderer) continue;
                var mf = r.GetComponent<MeshFilter>();
                string n = mf != null && mf.sharedMesh != null ? mf.sharedMesh.name : r.name;
                var m = Regex.Match(n, @"_LOD(\d+)$");
                if (!m.Success) m = Regex.Match(r.name, @"_LOD(\d+)$");
                if (!m.Success) continue;
                list.Add(r);
                levels.Add(int.Parse(m.Groups[1].Value));
            }
            if (list.Count == 0 || levels.Count < 2) return;
            var lod = root.AddComponent<ArtLod>();
            lod.renderers = list.ToArray();
            Debug.Log("[ArtLookup] T49 ArtLod " + root.name + " renderers=" + list.Count +
                      " levels=" + levels.Count);
        }

        // T50: <Name>_Collider.fbx next to a model becomes an invisible MeshCollider on it.
        static void AddColliderModel(GameObject root, string artPath)
        {
            var asset = AssetDatabase.LoadAssetAtPath<GameObject>(ArtRules.ColliderPath(artPath));
            if (asset == null) return;
            var col = Object.Instantiate(asset, root.transform, false);
            col.name = root.name + ArtRules.ColliderSuffix;
            int added = 0;
            foreach (var mf in col.GetComponentsInChildren<MeshFilter>(true))
            {
                var renderer = mf.GetComponent<MeshRenderer>();
                if (renderer != null) Object.DestroyImmediate(renderer);
                if (mf.sharedMesh == null) continue;
                mf.gameObject.AddComponent<MeshCollider>().sharedMesh = mf.sharedMesh;
                Object.DestroyImmediate(mf);
                added++;
            }
            Debug.Log("[ArtLookup] collider " + artPath + " meshes=" + added);
        }
    }
}

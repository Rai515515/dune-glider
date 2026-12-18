// Finds art model files (from art_v3) and places them, or a coloured placeholder when art is missing.
using UnityEditor;
using UnityEngine;

namespace DuneTools
{
    public static class ArtLookup
    {
        public const string Root = "Assets/Art/ArtV3/";

        // Character paths (T26 corrects these to the real file names).
        public const string Sora = Root + "Characters/Sora/Sora_full.fbx";
        public const string Board = Root + "Characters/Sora/Board.fbx";
        public const string RebelLeader = Root + "Characters/RebelLeader/RebelLeader_full.fbx";
        public const string GuildMaster = Root + "Characters/GuildMaster/GuildMaster_full.fbx";
        public const string GearSeller = Root + "Characters/GearSeller/GearSeller_full.fbx";
        public const string FoodSeller = Root + "Characters/FoodSeller/FoodSeller_full.fbx";
        public const string CityGuard = Root + "Characters/CityGuard/CityGuard_full.fbx";
        public const string Villager = Root + "Characters/Villager/Villager_full.fbx";

        // World paths (T26 corrects these to the real file names).
        public const string CityWall = Root + "World/City/CityWall.fbx";
        public const string CityGate = Root + "World/City/CityGate.fbx";
        public const string CityHouse = Root + "World/City/CityHouse.fbx";
        public const string CityHouseTwoStorey = Root + "World/City/CityHouseTwoStorey.fbx";
        public const string MarketStall = Root + "World/City/MarketStall.fbx";
        public const string GuildHall = Root + "World/City/GuildHall.fbx";
        public const string Tent = Root + "World/Tent/Tent.fbx";
        public const string HomeDome = Root + "World/Home/HomeDome.fbx";
        public const string BoardRack = Root + "World/Home/BoardRack.fbx";
        public const string OasisWater = Root + "World/Oasis/OasisWater.fbx";
        public const string Rock = Root + "World/Rocks/Rock.fbx";

        // Loads the art file if it exists; otherwise builds a coloured primitive. Always logs which one.
        public static GameObject Spawn(string artPath, PrimitiveType fallback, Vector3 fallbackScale, Color colour, string name)
        {
            var asset = AssetDatabase.LoadAssetAtPath<GameObject>(artPath);
            if (asset != null)
            {
                var art = (GameObject)PrefabUtility.InstantiatePrefab(asset);
                art.name = name;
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
    }
}

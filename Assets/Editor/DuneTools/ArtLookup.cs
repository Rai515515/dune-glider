// Finds art model files (from art_v3) and places them, or a coloured placeholder when art is missing.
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

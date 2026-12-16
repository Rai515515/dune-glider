// Builds the playable slice "The Ember Basin" from code. Needs DesertTerrainBuilder to run first.
using DuneGlider.Animals;
using DuneGlider.Survival;
using DuneGlider.World;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace DuneTools
{
    public static class SliceSceneBuilder
    {
        public const string ScenePath = "Assets/Scenes/Generated/Slice01.unity";
        const string Folder = DesertTerrainBuilder.Folder;

        [MenuItem("DuneTools/Build Slice Scene")]
        public static void Build()
        {
            TestSceneBuilder.EnsureFolder("Assets/Scenes/Generated");
            TestSceneBuilder.EnsureFolder(Folder);
            var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);

            var sun = SceneCommon.SunAndSky(Folder, 0.0022f);
            new GameObject("World").AddComponent<DayNightCycle>().sun = sun;

            var data = AssetDatabase.LoadAssetAtPath<TerrainData>(DesertTerrainBuilder.DataPath);
            if (data == null) throw new System.Exception("[DuneTools] FAIL: terrain data not found");
            var terrain = Terrain.CreateTerrainGameObject(data).GetComponent<Terrain>();
            var ground = new Material(TestSceneBuilder.FindShaderOrFail("Universal Render Pipeline/Terrain/Lit"));
            TestSceneBuilder.SaveAsset(ground, Folder + "/TerrainMat.mat");
            terrain.materialTemplate = ground;
            terrain.drawInstanced = true;

            BuildRocks(terrain);

            var spawn = OnGround(terrain, 790f, 760f, 2f);
            SceneCommon.PlayerAndCamera(Folder, spawn);
            new GameObject("Camp").transform.position = spawn;

            var water = SceneCommon.Shape(PrimitiveType.Cylinder, "OasisWater",
                SceneCommon.Lit(Folder, "Water", new Color(0.15f, 0.45f, 0.65f)), false);
            water.transform.localScale = new Vector3(6f, 0.05f, 6f);
            water.transform.position = OnGround(terrain, DesertTerrainBuilder.Oasis.x, DesertTerrainBuilder.Oasis.y, 0.15f);
            water.AddComponent<WaterSource>();

            BuildSandbucks(terrain);

            EditorSceneManager.SaveScene(scene, ScenePath);
            AssetDatabase.SaveAssets();
            Debug.Log("[DuneTools] SLICE SCENE OK: " + ScenePath);
        }

        static void BuildSandbucks(Terrain terrain)
        {
            var hide = SceneCommon.Lit(Folder, "Sandbuck", new Color(0.45f, 0.28f, 0.15f));
            var meat = SceneCommon.Lit(Folder, "Meat", new Color(0.65f, 0.12f, 0.1f));
            var spots = new[] { new Vector2(850f, 700f), new Vector2(866f, 712f),
                                new Vector2(838f, 684f), new Vector2(872f, 690f) };
            for (int i = 0; i < spots.Length; i++)
            {
                var buck = SceneCommon.Shape(PrimitiveType.Capsule, "Sandbuck_" + (i + 1), hide, true);
                buck.transform.localScale = new Vector3(0.6f, 0.5f, 1.2f);
                buck.transform.position = OnGround(terrain, spots[i].x, spots[i].y, 0.6f);
                buck.AddComponent<Health>().maxHealth = 30f;
                buck.AddComponent<SandbuckAI>().meatMaterial = meat;
            }
        }

        public static Vector3 OnGround(Terrain terrain, float x, float z, float above)
        {
            float y = terrain.SampleHeight(new Vector3(x, 0f, z)) + terrain.transform.position.y;
            return new Vector3(x, y + above, z);
        }

        // Low flat rock slabs you can walk or slide onto.
        static void BuildRocks(Terrain terrain)
        {
            var grey = SceneCommon.Lit(Folder, "Rock", new Color(0.38f, 0.33f, 0.3f));
            for (int i = 0; i < DesertTerrainBuilder.Rocks.Length; i++)
            {
                var c = DesertTerrainBuilder.Rocks[i];
                var rock = SceneCommon.Shape(PrimitiveType.Cube, "SafeRock_" + (i + 1), grey, true);
                rock.transform.localScale = new Vector3(56f, 2f, 56f);
                rock.transform.position = OnGround(terrain, c.x, c.y, -0.7f);
                rock.AddComponent<SafeZone>();
            }
        }
    }
}

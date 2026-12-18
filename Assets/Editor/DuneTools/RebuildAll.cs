// Rebuilds EVERYTHING that is generated from code: project settings + all scenes + build scene list.
// The cloud build runs this before every build, so generated scenes never need to be committed.
// Rahul: in Unity, menu DuneTools > Rebuild Everything (do this after pulling new work).
// AIs: when you add a new scene builder, call it below AND update the scene list. Nothing else.
using UnityEditor;
using UnityEngine;

namespace DuneTools
{
    public static class RebuildAll
    {
        [MenuItem("DuneTools/Rebuild Everything")]
        public static void Run()
        {
            ProjectSetup.Run();

            // 0) Art v3: build materials from the textures (only if the art folder exists).
            var artRoot = AssetDatabase.LoadAssetAtPath<UnityEngine.Object>("Assets/Art/ArtV3");
            if (artRoot != null)
            {
                var previous = Selection.activeObject;
                Selection.activeObject = artRoot;
                bool ok = EditorApplication.ExecuteMenuItem("Dune/Art v3/Setup Materials In Selected Folder");
                Selection.activeObject = previous;
                Debug.Log("[DuneTools] ArtV3 materials setup: " + ok);
            }

            // 1) Scene builders, one line each.
            DesertTerrainBuilder.Build();
            SliceSceneBuilder.Build();
            TestSceneBuilder.Build();
            // T08 adds here: SliceSceneBuilder.Build();

            // 2) Scenes in the game. The FIRST one is where the game starts.
            EditorBuildSettings.scenes = new[]
            {
                // T08 adds Slice01 as the FIRST line here.
                new EditorBuildSettingsScene(SliceSceneBuilder.ScenePath, true),
                new EditorBuildSettingsScene(TestSceneBuilder.ScenePath, true),
            };

            AssetDatabase.SaveAssets();
            Debug.Log("[DuneTools] REBUILD ALL OK");
        }
    }
}

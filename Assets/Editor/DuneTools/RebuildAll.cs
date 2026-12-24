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
            UiImport.EnsureImported();   // T81

            // 0) Art v3: create URP materials from the textures and set Humanoid character rigs.
            // Called directly (no Selection or menu item) so it works the same in cloud batch builds.
            var artRoot = AssetDatabase.LoadAssetAtPath<UnityEngine.Object>(ArtV3Import.ArtRoot);
            if (artRoot != null)
            {
                int chars = ArtV3Import.EnsureModelsImported();
                int mats = ArtV3Import.SetupFolder(ArtV3Import.ArtRoot);
                Debug.Log("[DuneTools] ArtV3 materials setup: " + mats + " materials, " + chars + " character avatars");
            }

            // T42: import the Quaternius UAL libraries as Humanoid and generate Animator Controllers from code.
            int clips = AnimationBuilder.Build();
            Debug.Log("[DuneTools] Animation controllers built from " + clips + " UAL clips");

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

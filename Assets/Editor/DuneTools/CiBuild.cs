// Called by the cloud build (GitHub Actions + GameCI): buildMethod DuneTools.CiBuild.Build
// 1) rebuilds all generated scenes, 2) builds the game for the target the cloud asked for.
// Exits with code 1 if anything fails, so the cloud run turns red.
using System;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.Build.Reporting;
using UnityEngine;

namespace DuneTools
{
    public static class CiBuild
    {
        public static void Build()
        {
            try
            {
                RebuildAll.Run();

                BuildTarget target = EditorUserBuildSettings.activeBuildTarget;
                string path = GetArg("-customBuildPath");
                if (string.IsNullOrEmpty(path)) path = DefaultPath(target);
                string folder = Path.GetDirectoryName(Path.GetFullPath(path));
                if (!string.IsNullOrEmpty(folder)) Directory.CreateDirectory(folder);

                string[] scenes = EditorBuildSettings.scenes
                    .Where(s => s.enabled)
                    .Select(s => s.path)
                    .ToArray();
                if (scenes.Length == 0)
                    throw new Exception("[DuneTools] No scenes in build settings (check RebuildAll.cs)");

                var options = new BuildPlayerOptions
                {
                    scenes = scenes,
                    locationPathName = path,
                    target = target,
                    options = BuildOptions.None
                };
                BuildReport report = BuildPipeline.BuildPlayer(options);
                bool ok = report.summary.result == BuildResult.Succeeded;
                Debug.Log("[DuneTools] BUILD " + (ok ? "OK" : "FAILED") + " target=" + target +
                          " path=" + path + " errors=" + report.summary.totalErrors);
                if (ok) Debug.Log("Build succeeded!");
                EditorApplication.Exit(ok ? 0 : 1);
            }
            catch (Exception e)
            {
                Debug.LogException(e);
                Debug.LogError("[DuneTools] BUILD FAILED (exception above)");
                EditorApplication.Exit(1);
            }
        }

        static string GetArg(string name)
        {
            string[] args = Environment.GetCommandLineArgs();
            for (int i = 0; i < args.Length - 1; i++)
                if (args[i] == name) return args[i + 1];
            return null;
        }

        static string DefaultPath(BuildTarget target)
        {
            if (target == BuildTarget.Android) return "build/Android/DuneGlider.apk";
            if (target == BuildTarget.StandaloneLinux64) return "build/StandaloneLinux64/DuneGlider.x86_64";
            return "build/" + target + "/DuneGlider";
        }
    }
}

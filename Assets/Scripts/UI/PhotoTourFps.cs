// T49: measures real frame rate at each fixed photo spot on the Linux build and reports PASS/FAIL.
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace DuneGlider.UI
{
    public static class PhotoTourFps
    {
        public const float MinFps = 30f;
        public const int SampleFrames = 24;
        public const float MaxSeconds = 0.75f;
        static readonly List<string> lines = new List<string>();
        static float worst = 999f;
        static string worstName = "";
        public static bool Failed { get; private set; }

        public static void Reset()
        {
            lines.Clear();
            worst = 999f;
            worstName = "";
            Failed = false;
        }

        // Samples up to SampleFrames real frames (or MaxSeconds) with the camera already at the spot.
        public static IEnumerator Measure(string name)
        {
            yield return null;
            float t0 = Time.realtimeSinceStartup;
            int frames = 0;
            while (frames < SampleFrames && Time.realtimeSinceStartup - t0 < MaxSeconds)
            {
                yield return null;
                frames++;
            }
            float secs = Mathf.Max(0.0001f, Time.realtimeSinceStartup - t0);
            float fps = frames / secs;
            if (fps < worst) { worst = fps; worstName = name; }
            if (fps < MinFps) Failed = true;
            lines.Add(name + " fps=" + fps.ToString("0.0") + " frames=" + frames + " secs=" +
                      secs.ToString("0.00") + (fps < MinFps ? " BELOW 30 FAIL" : " PASS"));
            Debug.Log("[PhotoTour] T49 fps " + name + "=" + fps.ToString("0.0"));
        }

        public static void AppendReport(System.Text.StringBuilder sb)
        {
            sb.AppendLine("FPS at photo spots (T49, Linux laptop, 1280x720 window, vsync off, min 30 FPS):");
            foreach (var l in lines) sb.AppendLine(l);
            sb.AppendLine("T49 FPS result: " + (Failed ? "FAIL" : "PASS") + " spots=" + lines.Count +
                          " worst=" + worst.ToString("0.0") + " FPS at " + worstName);
        }
    }
}

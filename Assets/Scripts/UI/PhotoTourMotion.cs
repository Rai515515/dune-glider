// T44/T45: screen-space motion measurement for the photo tour (character-rect crop + frozen baseline).
// Projects the character's renderer bounds to the screen, crops frame 1 vs frame 4 and compares pixels.
using System.Collections.Generic;
using UnityEngine;

namespace DuneGlider.UI
{
    public static class PhotoTourMotion
    {
        // Projected screen rectangle of the character's renderers (plus optional extra, e.g. the board), with margin.
        public static RectInt ScreenRect(Camera cam, Transform character, GameObject extra)
        {
            const int margin = PhotoTourSequences.CropMarginPixels;
            if (cam == null || character == null) return new RectInt();
            float minX = float.MaxValue, minY = float.MaxValue, maxX = float.MinValue, maxY = float.MinValue;
            bool any = false;
            var renderers = new List<Renderer>(character.GetComponentsInChildren<Renderer>(true));
            if (extra != null)
                renderers.AddRange(extra.GetComponentsInChildren<Renderer>(true));
            foreach (var r in renderers)
            {
                if (r == null || !r.enabled || !r.gameObject.activeInHierarchy) continue;
                if (r is ParticleSystemRenderer || r is LineRenderer || r is TrailRenderer) continue;
                Bounds b = r.bounds;
                for (int cx = -1; cx <= 1; cx += 2)
                    for (int cy = -1; cy <= 1; cy += 2)
                        for (int cz = -1; cz <= 1; cz += 2)
                        {
                            Vector3 corner = b.center + Vector3.Scale(b.extents, new Vector3(cx, cy, cz));
                            Vector3 vp = cam.WorldToViewportPoint(corner);
                            if (vp.z <= 0f) continue;
                            float px = vp.x * PhotoTour.Width, py = vp.y * PhotoTour.Height;
                            minX = Mathf.Min(minX, px); maxX = Mathf.Max(maxX, px);
                            minY = Mathf.Min(minY, py); maxY = Mathf.Max(maxY, py);
                            any = true;
                        }
            }
            if (!any) return new RectInt();
            int x0 = Mathf.Clamp(Mathf.FloorToInt(minX) - margin, 0, PhotoTour.Width - 1);
            int y0 = Mathf.Clamp(Mathf.FloorToInt(minY) - margin, 0, PhotoTour.Height - 1);
            int x1 = Mathf.Clamp(Mathf.CeilToInt(maxX) + margin, 0, PhotoTour.Width - 1);
            int y1 = Mathf.Clamp(Mathf.CeilToInt(maxY) + margin, 0, PhotoTour.Height - 1);
            return new RectInt(x0, y0, Mathf.Max(1, x1 - x0), Mathf.Max(1, y1 - y0));
        }

        public static RectInt Union(RectInt a, RectInt b)
        {
            if (a.width <= 0 || a.height <= 0) return b;
            if (b.width <= 0 || b.height <= 0) return a;
            int x0 = Mathf.Min(a.xMin, b.xMin), y0 = Mathf.Min(a.yMin, b.yMin);
            int x1 = Mathf.Max(a.xMax, b.xMax), y1 = Mathf.Max(a.yMax, b.yMax);
            return new RectInt(x0, y0, x1 - x0, y1 - y0);
        }

        public static void Full(Color32[] a, Color32[] b, out float meanAbs, out float changedFraction)
        {
            Crop(a, b, new RectInt(0, 0, PhotoTour.Width, PhotoTour.Height), out meanAbs, out changedFraction);
        }

        // Compare only pixels inside area (row-major bottom-up, matching Color32[] from GetPixels32).
        public static void Crop(Color32[] a, Color32[] b, RectInt area,
            out float meanAbs, out float changedFraction)
        {
            meanAbs = 0f;
            changedFraction = 0f;
            if (a == null || b == null || a.Length != b.Length || a.Length == 0) return;
            int w = PhotoTour.Width, h = PhotoTour.Height;
            if (w * h > a.Length) return;
            int x0 = Mathf.Clamp(area.x, 0, w - 1), y0 = Mathf.Clamp(area.y, 0, h - 1);
            int x1 = Mathf.Clamp(area.x + area.width, x0 + 1, w);
            int y1 = Mathf.Clamp(area.y + area.height, y0 + 1, h);
            long sum = 0, changed = 0, count = 0;
            for (int y = y0; y < y1; y++)
                for (int x = x0; x < x1; x++)
                {
                    int i = y * w + x;
                    int dr = System.Math.Abs((int)a[i].r - b[i].r);
                    int dg = System.Math.Abs((int)a[i].g - b[i].g);
                    int db = System.Math.Abs((int)a[i].b - b[i].b);
                    sum += dr + dg + db;
                    if (dr + dg + db > 6) changed++;
                    count++;
                }
            if (count == 0) return;
            meanAbs = (float)(sum / (count * 3.0 * 255.0));
            changedFraction = (float)(changed / (double)count);
        }
    }
}

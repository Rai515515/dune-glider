// T74: short messages near the top of the screen ("+12 coins", "New best time"). New ones push old ones up.
// T81: each gets its own little picture; tricks are written big.
using System.Collections.Generic;
using UnityEngine;

namespace DuneGlider.UI
{
    public class Toast : MonoBehaviour
    {
        class Line { public string text, icon; public float start, end; public bool big; }

        static Toast instance;
        readonly List<Line> lines = new List<Line>();

        void Awake() { useGUILayout = false; }

        public static void Show(string text, float seconds = 2.2f)
        {
            if (instance == null) instance = new GameObject("Toast").AddComponent<Toast>();
            var all = instance.lines;
            foreach (var l in all) if (l.text == text) { l.end = Time.time + seconds; return; }
            if (all.Count > 2) all.RemoveAt(0);
            all.Add(new Line { text = text, icon = Ui.IconFor(text), big = text.Contains("BACKFLIP"), start = Time.time, end = Time.time + seconds });
        }

        void Update() { lines.RemoveAll(l => Time.time > l.end); }

        void OnGUI()
        {
            if (lines.Count == 0 || !Ui.Painting || DialogueBox.IsOpen) return;
            GUI.depth = 5;
            float x = Ui.Width * 0.5f, y = ActCard.BannerOpen ? 440f : 196f;      // under the big banner, not behind it
            for (int i = lines.Count - 1; i >= 0; i--)
            {
                var l = lines[i];
                float came = Mathf.Clamp01((Time.time - l.start) * 5f), ease = 1f - (1f - came) * (1f - came);
                Ui.Alpha = came * Mathf.Clamp01((l.end - Time.time) * 3f);
                if (l.big) { Trick(l, x, y, ease); y -= 78f; }
                else { Pill(l, x, y, ease); y -= 48f; }
            }
            Ui.Alpha = 1f;
            Ui.Shift = Vector2.zero;
        }

        static void Pill(Line l, float x, float y, float ease)
        {
            float text = Ui.Measure(l.text, Face.Bold, 22f), w = text + 74f;
            Ui.Shift = new Vector2(0f, 14f * (1f - ease));
            Ui.Plate(new Rect(x - w * 0.5f, y, w, 42f), Ui.Fade(Ui.Ink, 0.93f), 10f);
            Ui.Plate(new Rect(x - w * 0.5f, y, 46f, 42f), Ui.Madder, 10f);
            Ui.Icon(l.icon, x - w * 0.5f + 23f, y + 21f, 28f, Ui.Ivory);
            Ui.Text(new Rect(x - w * 0.5f + 58f, y, text + 20f, 42f), l.text, Face.Bold, 22f, Ui.Ivory);
        }

        static void Trick(Line l, float x, float y, float ease)
        {
            int cut = l.text.IndexOf("  ");
            string head = cut > 0 ? l.text.Substring(0, cut) : l.text, small = cut > 0 ? l.text.Substring(cut + 2) : "";
            float size = 50f + 26f * (1f - ease);
            Ui.Shift = Vector2.zero;
            Ui.Image("glow", new Rect(x - 330f, y - 66f, 660f, 170f), Ui.Fade(Ui.Ink, 0.7f));
            Ui.Text(new Rect(x - 400f, y - 30f, 800f, 62f), head, Face.Head, size, Ui.Brass, TextAnchor.MiddleCenter, false, 0.9f);
            Ui.Text(new Rect(x - 400f, y + 26f, 800f, 28f), small, Face.Bold, 21f, Ui.Ivory, TextAnchor.MiddleCenter, false, 0.85f);
        }
    }
}

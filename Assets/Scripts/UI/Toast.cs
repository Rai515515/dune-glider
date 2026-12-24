// T74: short messages near the top of the screen ("+12 coins", "New best time"). New ones push old ones up.
using System.Collections.Generic;
using UnityEngine;

namespace DuneGlider.UI
{
    public class Toast : MonoBehaviour
    {
        class Line { public string text; public float start, end; }

        static Toast instance;
        readonly List<Line> lines = new List<Line>();
        GUIStyle style;

        public static void Show(string text, float seconds = 2.2f)
        {
            if (instance == null) instance = new GameObject("Toast").AddComponent<Toast>();
            var all = instance.lines;
            foreach (var l in all) if (l.text == text) { l.end = Time.time + seconds; return; }
            if (all.Count > 2) all.RemoveAt(0);
            all.Add(new Line { text = text, start = Time.time, end = Time.time + seconds });
        }

        void Update() { lines.RemoveAll(l => Time.time > l.end); }

        void OnGUI()
        {
            if (lines.Count == 0 || ChoiceMenu.IsOpen || MapScreen.IsOpen) return;
            float scale = Mathf.Max(1f, Screen.height) / 720f;
            GUI.matrix = Matrix4x4.Scale(new Vector3(scale, scale, 1f));
            float width = Screen.width / scale;
            if (style == null)
                style = new GUIStyle(GUI.skin.label) { fontSize = 24, fontStyle = FontStyle.Bold, alignment = TextAnchor.MiddleCenter, wordWrap = false };
            for (int i = 0; i < lines.Count; i++)
            {
                var l = lines[lines.Count - 1 - i];
                float a = Mathf.Clamp01((Time.time - l.start) * 6f) * Mathf.Clamp01((l.end - Time.time) * 3f);
                var r = new Rect(width * 0.5f - 480f, 214f - i * 40f, 960f, 36f);
                float w = style.CalcSize(new GUIContent(l.text)).x + 36f;
                GUI.color = new Color(0.05f, 0.035f, 0.02f, 0.62f * a);
                GUI.DrawTexture(new Rect(width * 0.5f - w * 0.5f, r.y, w, r.height), Texture2D.whiteTexture);
                GUI.color = new Color(1f, 0.9f, 0.7f, a);
                GUI.Label(r, l.text, style);
            }
            GUI.color = Color.white;
        }
    }
}

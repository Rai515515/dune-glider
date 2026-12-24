// T81: the look of the whole interface in one place: colours, letters, woven bands, plates, icons, gauges.
// Everything is drawn on a screen 720 units high, so it is the same size on a phone and a computer.
// Pictures and fonts: Assets/Art/Ui/Resources/Ui (drawn by tools in the cloud chat; see CREDITS.md there).
using System.Collections.Generic;
using DuneGlider.Courier;
using UnityEngine;

namespace DuneGlider.UI
{
    public enum Face { Head, Body, Bold }

    public static class Ui
    {
        public static readonly Color Ink = new Color(0.071f, 0.078f, 0.157f);
        public static readonly Color Indigo = new Color(0.118f, 0.137f, 0.259f);
        public static readonly Color Madder = new Color(0.698f, 0.212f, 0.157f);
        public static readonly Color Brass = new Color(0.886f, 0.659f, 0.259f);
        public static readonly Color Ivory = new Color(0.965f, 0.918f, 0.816f);
        public static readonly Color Teal = new Color(0.247f, 0.655f, 0.627f);
        public static readonly Color Umber = new Color(0.24f, 0.13f, 0.08f);
        public static readonly Color Water = new Color(0.33f, 0.68f, 0.86f);
        public static readonly Color Food = new Color(0.93f, 0.66f, 0.28f);
        public static readonly Color Blood = new Color(0.86f, 0.30f, 0.22f);

        // Icon sheet: 8 x 8 pictures, in this order.
        const string IconNames = "water food health coin board boost flip use talk map bag sun moon parcel clock engine_2 engine_3 board_wax quiet_wraps sealed_case warm_cloak lantern camp_kit water_skin flask dates rock trust lock check leave sound gear home oasis camp hessa tent sleep devil wind powder story skull cold book quill compass speed trophy camel cape pause play diamond arrow close minus plus worm hop brass_rails city";

        // Set before drawing, back to 1 and zero after: fades and slides whole groups.
        public static float Alpha = 1f;
        public static Vector2 Shift;

        static readonly Dictionary<string, Texture2D> pictures = new Dictionary<string, Texture2D>();
        static readonly Dictionary<string, int> icons = new Dictionary<string, int>();
        static readonly Dictionary<int, GUIStyle> letters = new Dictionary<int, GUIStyle>();
        static readonly Dictionary<string, GUIStyle> frames = new Dictionary<string, GUIStyle>();
        static readonly GUIContent content = new GUIContent("");
        static Font[] fonts;

        public static float Scale => Mathf.Max(1f, Screen.height) / 720f;
        public static float Width => Screen.width / Scale;
        public static float Now => Time.unscaledTime;
        public static bool Painting => Event.current != null && Event.current.type == EventType.Repaint && Screen.height > 0;

        // ---- movement -------------------------------------------------------------------------------------
        // 0 to 1 in "seconds" since "start", quick at first and soft at the end.
        public static float Ease(float start, float seconds)
        {
            float t = Mathf.Clamp01((Now - start) / Mathf.Max(0.01f, seconds));
            return 1f - (1f - t) * (1f - t) * (1f - t);
        }

        public static float Pulse(float speed) { return 0.5f + 0.5f * Mathf.Sin(Now * speed); }
        public static Color Fade(Color c, float a) { return new Color(c.r, c.g, c.b, c.a * a); }

        // ---- pictures -------------------------------------------------------------------------------------
        public static Texture2D Picture(string name)
        {
            if (pictures.TryGetValue(name, out var t) && t != null) return t;
            t = Resources.Load<Texture2D>("Ui/" + name);
            if (t == null) { Debug.LogWarning("[Ui] missing picture " + name); t = Texture2D.whiteTexture; }
            pictures[name] = t;
            return t;
        }

        // The game mixes colours in linear light; GUI.color is not converted by Unity, so do it here.
        static void Tint(Color c)
        {
            c.a *= Alpha;
            GUI.color = QualitySettings.activeColorSpace == ColorSpace.Linear ? c.linear : c;
        }

        // Letters are different: Unity converts their colour itself (seen in the web build).
        static void Pen(Color c)
        {
            c.a *= Alpha;
            GUI.color = c;
        }

        static Rect Pixels(Rect r)
        {
            float s = Scale;
            return new Rect((r.x + Shift.x) * s, (r.y + Shift.y) * s, r.width * s, r.height * s);
        }

        public static void Image(string name, Rect r, Color c) { Image(Picture(name), r, c); }

        public static void Image(Texture picture, Rect r, Color c)
        {
            if (c.a * Alpha <= 0.003f) return;
            GUI.matrix = Matrix4x4.identity;
            Tint(c);
            GUI.DrawTexture(Pixels(r), picture);
            GUI.color = Color.white;
        }

        public static void Part(string name, Rect r, Rect part, Color c)
        {
            if (c.a * Alpha <= 0.003f) return;
            GUI.matrix = Matrix4x4.identity;
            Tint(c);
            GUI.DrawTextureWithTexCoords(Pixels(r), Picture(name), part);
            GUI.color = Color.white;
        }

        public static void Fill(Rect r, Color c) { Image(Texture2D.whiteTexture, r, c); }

        // A framed picture whose corners keep their size: "corner" = how big a corner is on screen.
        static void Frame(string name, Rect r, int cut, float corner, Color c)
        {
            if (c.a * Alpha <= 0.003f) return;
            if (!frames.TryGetValue(name, out var style))
            {
                style = new GUIStyle { border = new RectOffset(cut, cut, cut, cut) };
                style.normal.background = Picture(name);
                frames[name] = style;
            }
            float k = corner * Scale / cut;
            Rect p = Pixels(r);
            GUI.matrix = Matrix4x4.Scale(new Vector3(k, k, 1f));
            Tint(c);
            style.Draw(new Rect(p.x / k, p.y / k, p.width / k, p.height / k), false, false, false, false);
            GUI.matrix = Matrix4x4.identity;
            GUI.color = Color.white;
        }

        // The big dark cloth panel with a brass seam.
        public static void Panel(Rect r) { Frame("panel", r, 44, 30f, Color.white); }
        // A plain plate with cut corners, any colour, and its outline.
        public static void Plate(Rect r, Color c, float corner = 9f) { Frame("plate", r, 15, corner, c); }
        public static void Edge(Rect r, Color c, float corner = 9f) { Frame("edge", r, 15, corner, c); }

        // The woven band; its pattern keeps its shape at any width.
        public static void Band(Rect r, float a = 1f)
        {
            float repeat = r.width / (r.height * 256f / 60f);
            Part("kilim", r, new Rect(0.5f - repeat * 0.5f, 0f, repeat, 1f), new Color(1f, 1f, 1f, a));
        }

        public static void Ornament(float x, float y, float width, Color c)
        {
            Image("ornament", new Rect(x - width * 0.5f, y - width / 32f, width, width / 16f), c);
        }

        public static void Icon(string name, Rect r, Color c)
        {
            if (icons.Count == 0)
            {
                string[] all = IconNames.Split(' ');
                for (int i = 0; i < all.Length; i++) icons[all[i]] = i;
            }
            if (string.IsNullOrEmpty(name) || !icons.TryGetValue(name, out int n)) return;
            Part("icons", r, new Rect((n % 8) / 8f, 1f - (n / 8 + 1) / 8f, 0.125f, 0.125f), c);
        }

        public static void Icon(string name, float x, float y, float size, Color c)
        {
            Icon(name, new Rect(x - size * 0.5f, y - size * 0.5f, size, size), c);
        }

        // Turned around its middle (map arrow, off-screen marker).
        public static void IconTurned(string name, float x, float y, float size, float degrees, Color c)
        {
            GUI.matrix = Matrix4x4.identity;
            float s = Scale;
            var middle = new Vector2((x + Shift.x) * s, (y + Shift.y) * s);
            GUIUtility.RotateAroundPivot(degrees, middle);
            var turned = GUI.matrix;
            if (icons.Count == 0) Icon("", x, y, 0f, c);
            if (!icons.TryGetValue(name, out int n)) { GUI.matrix = Matrix4x4.identity; return; }
            GUI.matrix = turned;
            Tint(c);
            GUI.DrawTextureWithTexCoords(Pixels(new Rect(x - size * 0.5f, y - size * 0.5f, size, size)), Picture("icons"),
                new Rect((n % 8) / 8f, 1f - (n / 8 + 1) / 8f, 0.125f, 0.125f));
            GUI.color = Color.white;
            GUI.matrix = Matrix4x4.identity;
        }

        // A round gauge that fills like a clock hand, 0 to 1.
        public static void Ring(float x, float y, float size, float value, Color c)
        {
            int n = Mathf.Clamp(Mathf.RoundToInt(value * 63f), 0, 63);
            if (n == 0) return;
            Part("ring", new Rect(x - size * 0.5f, y - size * 0.5f, size, size),
                new Rect((n % 8) / 8f, 1f - (n / 8 + 1) / 8f, 0.125f, 0.125f), c);
        }

        // The bow of ticks over the speed, 0 to 1.
        public static void Bow(Rect r, float value, Color c)
        {
            int n = Mathf.Clamp(Mathf.CeilToInt(value * 31f), 0, 31);
            if (n == 0) return;
            Part("arc", r, new Rect((n % 4) / 4f, 1f - (n / 4 + 1) / 8f, 0.25f, 0.125f), c);
        }

        // A colour that is strong at the edges of the screen and clear in the middle.
        public static void Vignette(Color c) { Image("vignette", new Rect(0f, 0f, Width, 720f), c); }

        // ---- letters --------------------------------------------------------------------------------------
        static GUIStyle Letters(Face face, float size, TextAnchor anchor, bool wrap)
        {
            int px = Mathf.Max(8, Mathf.RoundToInt(size * Scale));
            int key = px * 64 + (int)anchor * 6 + (int)face * 2 + (wrap ? 1 : 0);
            if (letters.TryGetValue(key, out var style)) return style;
            if (fonts == null)
                fonts = new[] { Resources.Load<Font>("Ui/Head"), Resources.Load<Font>("Ui/Body"), Resources.Load<Font>("Ui/BodyBold") };
            if (letters.Count > 240) letters.Clear();      // the window was resized many times
            style = new GUIStyle { font = fonts[(int)face], fontSize = px, alignment = anchor, wordWrap = wrap };
            style.normal.textColor = Color.white;
            letters[key] = style;
            return style;
        }

        public static void Text(Rect r, string text, Face face, float size, Color c,
            TextAnchor anchor = TextAnchor.MiddleLeft, bool wrap = false, float shadow = 0f)
        {
            if (string.IsNullOrEmpty(text) || c.a * Alpha <= 0.003f) return;
            GUI.matrix = Matrix4x4.identity;
            var style = Letters(face, size, anchor, wrap);
            Rect p = Pixels(r);
            if (shadow > 0f)
            {
                float d = Mathf.Max(1f, size * 0.055f * Scale);
                Pen(new Color(0.03f, 0.03f, 0.08f, c.a * shadow));
                GUI.Label(new Rect(p.x + d, p.y + d, p.width, p.height), text, style);
            }
            Pen(c);
            GUI.Label(p, text, style);
            GUI.color = Color.white;
        }

        public static float Measure(string text, Face face, float size)
        {
            if (string.IsNullOrEmpty(text)) return 0f;
            content.text = text;
            return Letters(face, size, TextAnchor.MiddleLeft, false).CalcSize(content).x / Scale;
        }

        // A key of the keyboard, for hints. Returns its width.
        public static float KeyCap(float x, float y, string key, float size = 26f)
        {
            float w = Mathf.Max(size, Measure(key, Face.Head, size * 0.6f) + size * 0.5f);
            Plate(new Rect(x, y, w, size), Ivory, 6f);
            Text(new Rect(x, y, w, size), key, Face.Head, size * 0.6f, Ink, TextAnchor.MiddleCenter);
            return w;
        }

        // ---- which picture fits which words ---------------------------------------------------------------
        public static string IconFor(string words)
        {
            if (string.IsNullOrEmpty(words)) return "diamond";
            foreach (var item in ItemBook.All)
                if (item.name == words) return item.id == ItemBook.Water ? "flask" : item.id;
            string w = words.ToLowerInvariant();
            if (words == "Back" || Has(w, "leave", "close", "not now")) return "leave";
            if (Has(w, "tap boost", "hold boost", "hold shift")) return "boost";
            if (Has(w, "steer", "ride your", "no room for the board")) return "board";
            if (Has(w, "landing")) return "hop";
            if (Has(w, "take it", "yes", "keep my game")) return "check";
            if (Has(w, "talk")) return "talk";
            if (Has(w, "sleep", "tent")) return Has(w, "sleep") ? "sleep" : "camp_kit";
            if (Has(w, "drink", "water")) return "flask";
            if (Has(w, "eat", "dates")) return "dates";
            if (Has(w, "start the game over", "delete")) return "skull";
            if (Has(w, "backflip", "flip")) return "flip";
            if (Has(w, "safe on rock")) return "rock";
            if (Has(w, "worm", "its ground")) return "worm";
            if (Has(w, "sandstorm", "wind")) return "wind";
            if (Has(w, "dust devil")) return "devil";
            if (Has(w, "best time")) return "trophy";
            if (Has(w, "fast delivery", "time ")) return "clock";
            if (Has(w, "powder", "last shipment")) return "powder";
            if (Has(w, "parcel", " to ")) return Has(w, "coins") || !Has(w, "boost", "ride") ? "parcel" : "board";
            if (Has(w, "coins")) return "coin";
            if (Has(w, "boost")) return "boost";
            if (Has(w, "board", "steer")) return "board";
            return "diamond";
        }

        static bool Has(string words, params string[] any)
        {
            foreach (var a in any) if (words.Contains(a)) return true;
            return false;
        }

        public static string PlaceIcon(string label)
        {
            switch (label)
            {
                case "City": return "city";
                case "Home": return "home";
                case "Oasis": return "oasis";
                case "Rebel camp": return "camp";
                case "Hessa": return "hessa";
                default: return "tent";
            }
        }

        public static readonly string[] GroupIcons = { "hessa", "oasis", "camp" };
    }
}

// T71: the desert map (M key or MAP button). Shows the ground, places, Sora and the delivery target.
// Worm grounds are never on it. The clock keeps running while you look.
using DuneGlider.Courier;
using DuneGlider.Player;
using DuneGlider.Sound;
using DuneGlider.World;
using UnityEngine;

namespace DuneGlider.UI
{
    public class MapScreen : MonoBehaviour
    {
        const int Size = 320;            // map picture, pixels
        const float View = 620f;         // on screen (screen is 720 high)

        static MapScreen instance;
        PlayerInputReader input;
        CourierState courier;
        Texture2D picture;
        bool open;
        int openedFrame;
        float openedAt;

        public static bool IsOpen => instance != null && instance.open;

        void Awake()
        {
            instance = this;
            useGUILayout = false;
            input = GetComponent<PlayerInputReader>();
            courier = GetComponent<CourierState>();
        }

        void OnDestroy()
        {
            if (instance == this) instance = null;
            if (picture != null) Destroy(picture);
        }

        void Update()
        {
            if (input == null) return;
            if (open)
            {
                if (Time.frameCount == openedFrame) return;
                if (input.MapPressed || input.InteractPressed || input.JumpPressed)
                {
                    open = false;
                    DialogueBox.ClosedFrame = Time.frameCount;
                }
                return;
            }
            if (!input.MapPressed || DialogueBox.IsOpen) return;
            if (picture == null) picture = Draw(Terrain.activeTerrain);
            open = true;
            openedAt = Ui.Now;
            Sfx.Play(Sfx.Open, 0.35f);
            openedFrame = Time.frameCount;
        }

        // The basin drawn on paper: warm hollows, light crests, height lines and a darker, worn rim.
        static Texture2D Draw(Terrain t)
        {
            var tex = new Texture2D(Size, Size, TextureFormat.RGB24, false) { wrapMode = TextureWrapMode.Clamp };
            var pixels = new Color[Size * Size];
            var heights = new float[(Size + 1) * (Size + 1)];
            for (int y = 0; y <= Size; y++)
                for (int x = 0; x <= Size; x++)
                    heights[y * (Size + 1) + x] = t != null ? t.terrainData.GetInterpolatedHeight(Mathf.Min(1f, (x + 0.5f) / Size), Mathf.Min(1f, (y + 0.5f) / Size)) : 0f;
            var low = new Color(0.66f, 0.50f, 0.33f);
            var high = new Color(0.95f, 0.86f, 0.68f);
            var line = new Color(0.50f, 0.34f, 0.21f);
            for (int y = 0; y < Size; y++)
                for (int x = 0; x < Size; x++)
                {
                    int i = y * (Size + 1) + x;
                    float h = heights[i], light = heights[i + Size + 2] - h;
                    Color c = Color.Lerp(low, high, Mathf.Clamp01(h / 60f)) * Mathf.Clamp(1f - light * 0.07f, 0.72f, 1.14f);
                    int step = Mathf.FloorToInt(h / 8f);
                    if (step != Mathf.FloorToInt(heights[i + 1] / 8f) || step != Mathf.FloorToInt(heights[i + Size + 1] / 8f)) c = Color.Lerp(c, line, 0.42f);
                    float u = x / (float)Size * 2f - 1f, v = y / (float)Size * 2f - 1f;
                    float rim = Mathf.Max(Mathf.Abs(u), Mathf.Abs(v)) + (Mathf.PerlinNoise(x * 0.05f, y * 0.05f) - 0.5f) * 0.16f;
                    c *= 1f - 0.4f * Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(0.84f, 1.05f, rim));
                    c *= 0.955f + 0.09f * Mathf.PerlinNoise(x * 0.31f + 40f, y * 0.31f);      // paper
                    c.a = 1f;
                    pixels[y * Size + x] = c;
                }
            tex.SetPixels(pixels);
            tex.Apply();
            return tex;
        }

        static Vector2 ToMap(Vector3 world, Rect map)
        {
            var t = Terrain.activeTerrain;
            float size = t != null ? t.terrainData.size.x : 1536f;
            Vector3 zero = t != null ? t.transform.position : Vector3.zero;
            float u = Mathf.Clamp01((world.x - zero.x) / size), v = Mathf.Clamp01((world.z - zero.z) / size);
            return new Vector2(map.x + u * map.width, map.yMax - v * map.height);
        }

        void OnGUI()
        {
            if (!open || !Ui.Painting) return;
            GUI.depth = -5;
            float width = Ui.Width, ease = Ui.Ease(openedAt, 0.35f);
            Ui.Fill(new Rect(0f, 0f, width, 720f), new Color(0.03f, 0.035f, 0.08f, 0.9f * ease));
            Ui.Alpha = ease;
            Ui.Shift = new Vector2(0f, 22f * (1f - ease));
            var map = new Rect((width - View) * 0.5f, 50f, View, View);
            Ui.Panel(new Rect(map.x - 20f, map.y - 20f, View + 40f, View + 40f));
            Ui.Image(picture, map, Color.white);
            Ui.Band(new Rect(map.x, map.y - 13f, View, 13f));
            Ui.Band(new Rect(map.x, map.yMax, View, 13f));
            Ui.Image("rose", new Rect(map.xMax - 122f, map.yMax - 122f, 110f, 110f), Ui.Fade(Color.white, 0.85f));
            Ui.Text(new Rect(map.xMax - 80f, map.yMax - 140f, 26f, 22f), "N", Face.Head, 18f, Ui.Umber, TextAnchor.MiddleCenter);

            Vector2 me = ToMap(transform.position, map);
            var target = courier != null && courier.HasCargo ? MapPlace.TargetPosition(courier.CurrentJob.targetId) : null;
            if (target.HasValue)
            {
                // Stitches from you to the person who waits.
                Vector2 to = ToMap(target.Value, map), way = to - me;
                int n = Mathf.Clamp(Mathf.FloorToInt(way.magnitude / 15f), 0, 60);
                for (int i = 1; i < n; i++)
                    Ui.Icon("diamond", me.x + way.x * i / n, me.y + way.y * i / n, 11f, Ui.Fade(Ui.Madder, 0.95f));
            }
            foreach (var place in MapPlace.All)
                if (place != null) Place(ToMap(place.transform.position, map), place, map.xMax);
            if (target.HasValue)
            {
                Vector2 to = ToMap(target.Value, map);
                float beat = Ui.Pulse(4f);
                Ui.Icon("diamond", to.x, to.y - 26f - beat * 4f, 34f, Ui.Ivory);
                Ui.Icon("diamond", to.x, to.y - 26f - beat * 4f, 26f, Ui.Madder);
            }
            float turn = Mathf.Atan2(transform.forward.x, transform.forward.z) * Mathf.Rad2Deg;
            Ui.IconTurned("arrow", me.x, me.y, 38f, turn, Ui.Ivory);
            Ui.IconTurned("arrow", me.x, me.y, 27f, turn, new Color(0.10f, 0.36f, 0.62f));

            float side = map.x - 20f - 24f - 22f;
            if (side > 110f) { Left(24f, side); Right(map.xMax + 42f, side); }
            Ui.Alpha = 1f;
            Ui.Shift = Vector2.zero;
        }

        void Place(Vector2 p, MapPlace place, float edge)
        {
            string icon = Ui.PlaceIcon(place.label);
            Ui.Icon(icon, p.x + 1f, p.y + 1.5f, 31f, Ui.Fade(Ui.Ivory, 0.75f));
            Ui.Icon(icon, p.x, p.y, 29f, Ui.Umber);
            float w = Ui.Measure(place.label, Face.Head, 18f);
            float x = place.labelLeft || p.x + 27f + w > edge ? p.x - 19f - w : p.x + 19f;
            Ui.Text(new Rect(x + 1f, p.y - 12f + place.labelDown + 1f, w + 8f, 26f), place.label, Face.Head, 18f, Ui.Fade(Ui.Ivory, 0.8f));
            Ui.Text(new Rect(x, p.y - 12f + place.labelDown, w + 8f, 26f), place.label, Face.Head, 18f, Ui.Umber);
        }

        void Left(float x, float w)
        {
            Ui.Text(new Rect(x, 44f, w, 46f), "The Basin", Face.Head, w > 200f ? 36f : 27f, Ui.Brass);
            Ui.Ornament(x + w * 0.5f, 102f, w, Ui.Fade(Ui.Brass, 0.7f));
            Ui.Text(new Rect(x, 118f, w, 200f), courier != null ? courier.Data.Goal() : "", Face.Body, 21f, Ui.Ivory, TextAnchor.UpperLeft, true);
            Ui.IconTurned("arrow", x + 12f, 582f, 24f, 0f, new Color(0.35f, 0.62f, 0.90f));
            Ui.Text(new Rect(x + 32f, 568f, w, 28f), "You", Face.Bold, 19f, Ui.Ivory);
            Ui.Icon("diamond", x + 12f, 614f, 24f, Ui.Madder);
            Ui.Text(new Rect(x + 32f, 600f, w, 28f), "Delivery", Face.Bold, 19f, Ui.Ivory);
            if (PlayerInputReader.TouchMode) Ui.Text(new Rect(x, 646f, w, 28f), "Tap to close", Face.Bold, 18f, Ui.Fade(Ui.Ivory, 0.7f));
            else
            {
                float k = Ui.KeyCap(x, 647f, "M", 26f);
                Ui.Text(new Rect(x + k + 8f, 646f, w, 28f), "Close", Face.Bold, 18f, Ui.Fade(Ui.Ivory, 0.8f));
            }
        }

        void Right(float x, float w)
        {
            if (courier == null || !courier.Act1Done) return;
            Ui.Text(new Rect(x, 44f, w, 46f), "Trust", Face.Head, w > 200f ? 30f : 25f, Ui.Brass);
            Ui.Ornament(x + w * 0.5f, 102f, w, Ui.Fade(Ui.Brass, 0.7f));
            for (int i = 0; i < Progress.GroupNames.Length; i++)
            {
                float y = 124f + i * 86f;
                int trust = courier.Data.trust[i];
                Ui.Icon(Ui.GroupIcons[i], x + 21f, y + 30f, 40f, trust >= Progress.TrustForChapter3 ? Ui.Brass : Ui.Ivory);
                Ui.Text(new Rect(x + 50f, y + 6f, w, 26f), Progress.GroupNames[i], Face.Head, 20f, Ui.Ivory);
                for (int k = 0; k < 5; k++)
                    Ui.Icon("diamond", x + 58f + k * 17f, y + 44f, 17f, trust > k ? Ui.Brass : Ui.Fade(Ui.Ivory, 0.22f));
            }
        }
    }
}

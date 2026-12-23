// T71: the desert map (M key or MAP button). Shows the ground, places, Sora and the delivery target.
// Worm grounds are never on it. The clock keeps running while you look.
using DuneGlider.Courier;
using DuneGlider.Player;
using DuneGlider.World;
using UnityEngine;

namespace DuneGlider.UI
{
    public class MapScreen : MonoBehaviour
    {
        const int Size = 192;            // map picture, pixels
        const float View = 620f;         // on screen (screen is 720 high)

        static MapScreen instance;
        PlayerInputReader input;
        CourierState courier;
        Texture2D picture;
        bool open;
        int openedFrame;
        GUIStyle label, title;

        public static bool IsOpen => instance != null && instance.open;

        void Awake()
        {
            instance = this;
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
            openedFrame = Time.frameCount;
        }

        // Sun-lit relief in paper colours, made once from the real ground.
        static Texture2D Draw(Terrain t)
        {
            var tex = new Texture2D(Size, Size, TextureFormat.RGB24, false) { wrapMode = TextureWrapMode.Clamp };
            var pixels = new Color[Size * Size];
            var low = new Color(0.60f, 0.45f, 0.30f);
            var high = new Color(0.93f, 0.82f, 0.62f);
            for (int y = 0; y < Size; y++)
                for (int x = 0; x < Size; x++)
                {
                    Color c = high;
                    if (t != null)
                    {
                        float u = (x + 0.5f) / Size, v = (y + 0.5f) / Size;
                        const float d = 1f / Size;
                        float h = t.terrainData.GetInterpolatedHeight(u, v);
                        float light = t.terrainData.GetInterpolatedHeight(u + d, v + d) - h;
                        c = Color.Lerp(low, high, Mathf.Clamp01(h / 60f)) * Mathf.Clamp(1f - light * 0.05f, 0.7f, 1.2f);
                    }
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
            if (!open) return;
            float scale = Mathf.Max(1f, Screen.height) / 720f;
            GUI.matrix = Matrix4x4.Scale(new Vector3(scale, scale, 1f));
            float width = Screen.width / scale;
            if (label == null)
            {
                label = new GUIStyle(GUI.skin.label) { fontSize = 16, fontStyle = FontStyle.Bold };
                label.normal.textColor = new Color(0.16f, 0.09f, 0.05f);
                title = new GUIStyle(GUI.skin.label) { fontSize = 18, wordWrap = true };
            }
            GUI.color = new Color(0f, 0f, 0f, 0.8f);
            GUI.DrawTexture(new Rect(0f, 0f, width, 720f), Texture2D.whiteTexture);
            GUI.color = Color.white;
            var map = new Rect((width - View) * 0.5f, 50f, View, View);
            GUI.DrawTexture(map, picture);

            foreach (var place in MapPlace.All)
                if (place != null) Dot(ToMap(place.transform.position, map), 9f, new Color(0.35f, 0.16f, 0.08f), place.label, place.labelLeft, place.labelDown);

            var target = courier != null && courier.HasCargo ? MapPlace.TargetPosition(courier.CurrentJob.targetId) : null;
            if (target.HasValue) Dot(ToMap(target.Value, map), 17f, new Color(0.85f, 0.2f, 0.1f), null);

            Vector2 me = ToMap(transform.position, map);
            Dot(me, 13f, new Color(0.1f, 0.35f, 0.75f), null);
            // A short tail of dots shows which way Sora faces.
            Vector3 f = transform.forward;
            for (int i = 1; i <= 3; i++) Dot(me + new Vector2(f.x, -f.z) * (7f + i * 5f), 4f, new Color(0.1f, 0.35f, 0.75f), null);

            GUI.Label(new Rect(16f, 60f, Mathf.Max(120f, map.x - 32f), 300f),
                courier != null ? courier.Data.Goal() : "", title);
            GUI.Label(new Rect(16f, 640f, Mathf.Max(120f, map.x - 32f), 60f),
                "Blue = you, red = delivery.\n" + (PlayerInputReader.TouchMode ? "Tap to close" : "[M] close"), title);
        }

        void Dot(Vector2 p, float size, Color colour, string text, bool left = false, float down = 0f)
        {
            GUI.color = colour;
            GUI.DrawTexture(new Rect(p.x - size * 0.5f, p.y - size * 0.5f, size, size), Texture2D.whiteTexture);
            GUI.color = Color.white;
            if (string.IsNullOrEmpty(text)) return;
            float x = left ? p.x - size * 0.5f - 4f - label.CalcSize(new GUIContent(text)).x : p.x + size * 0.5f + 4f;
            GUI.Label(new Rect(x, p.y - 12f + down, 220f, 26f), text, label);
        }
    }
}
